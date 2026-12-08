def most_visited(n: int, rounds: list[int]) -> list[int]:
    # Wrong on purpose: treats the walk as a plain climb from one checkpoint to the other, never passing sector n.
    low, high = min(rounds[0], rounds[-1]), max(rounds[0], rounds[-1])
    return list(range(low, high + 1))
