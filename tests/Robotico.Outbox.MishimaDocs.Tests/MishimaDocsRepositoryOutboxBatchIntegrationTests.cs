using MishimaDocs;
using MishimaDocs.IO;
using Robotico.Domain;
using Robotico.Repository.MishimaDocs;
using Xunit;

namespace Robotico.Outbox.MishimaDocs.Tests;

/// <summary>Atomic domain write + outbox enqueue through one <see cref="IMishimaWriteBatch"/>.</summary>
public sealed class MishimaDocsRepositoryOutboxBatchIntegrationTests
{
    private sealed class OrderEntity : IEntity<Guid>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "";
    }

    private static IMishimaDatabase CreateDatabase()
    {
        string path = Path.Combine(Path.GetTempPath(), "robotico-mishima-batch-" + Guid.NewGuid().ToString("N", null) + ".mishima");
        MishimaOpenOptions options = new() { DatabaseFilePath = path, CreateIfNotExists = true };
        return MishimaDatabaseFactory.OpenOrCreate(options, new PhysicalFileAccess());
    }

    [Fact]
    public async Task Repository_add_and_outbox_enqueue_commit_atomically_in_one_batch()
    {
        using IMishimaDatabase db = CreateDatabase();
        string ordersCollection = "orders_" + Guid.NewGuid().ToString("N", null);
        string outboxCollection = "outbox_" + Guid.NewGuid().ToString("N", null);
        using IMishimaWriteBatch batch = db.BeginWriteBatch();
        MishimaDocsRepository<OrderEntity, Guid> repository = new(db, ordersCollection, batch);
        MishimaDocsOutbox outbox = new(db, batch, outboxCollection);
        Guid orderId = Guid.NewGuid();

        Assert.True((await repository.AddAsync(new OrderEntity { Id = orderId, Name = "batch-order" })).IsSuccess());
        Assert.True((await outbox.EnqueueAsync(new OutboxTestMessage { Id = 1, Name = "placed" })).IsSuccess());
        Assert.True((await outbox.CommitAsync()).IsSuccess());

        IMishimaCollection orders = db.GetCollection(ordersCollection);
        IMishimaCollection outboxCol = db.GetCollection(outboxCollection);
        Assert.Single(orders.EnumerateDocumentIds());
        Assert.Single(outboxCol.EnumerateDocumentIds());
        Assert.True((await repository.GetByIdAsync(orderId)).IsSuccess(out OrderEntity? loaded));
        Assert.NotNull(loaded);
        Assert.Equal("batch-order", loaded.Name);
    }
}
