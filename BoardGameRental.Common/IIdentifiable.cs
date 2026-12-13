using System;

namespace BoardGameRental.Common;

public interface IIdentifiable
{
    Guid Id { get; }
}
