def longest_within_limit(values: list[int], limit: int) -> int:
    n = len(values)
    # From the longest down: the first length that fits is the largest that does.
    for length in range(n, 0, -1):
        # What each position costs when this many are chosen.
        costs = [length * (i + 1) + values[i] for i in range(n)]
        cheapest = sorted(costs)[:length]
        total = sum(cheapest)
        if total <= limit:
            return length
    return 0
