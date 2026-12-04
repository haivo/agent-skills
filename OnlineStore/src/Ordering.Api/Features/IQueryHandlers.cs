namespace Ordering.Api.Features
{
    public interface IQueryHandlers<TQuery, TResult>
    {
        Task<TResult> Handle(TQuery query, CancellationToken ct);
    }

    public interface ICommandHandlers<TCommand, TResult>
    {
        Task<TResult> Handle(TCommand command, CancellationToken ct);
    }
}
