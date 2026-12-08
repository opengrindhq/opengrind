def most_visited(n: int, rounds: list[int]) -> list[int]:
    start, end = rounds[0], rounds[-1]
    if start <= end:
        return list(range(start, end + 1))
    # The race wraps past sector n, so the low sectors up to the end and the high sectors from the start are all busiest.
    return list(range(1, end + 1)) + list(range(start, n + 1))
