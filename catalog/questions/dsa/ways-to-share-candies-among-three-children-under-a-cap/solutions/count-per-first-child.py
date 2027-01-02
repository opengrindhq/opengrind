def distribute_candies(n: int, limit: int) -> int:
    count = 0
    for first in range(min(n, limit) + 1):
        rest = n - first
        low = max(0, rest - limit)  # the second child needs at least this much so the third is within the limit
        high = min(rest, limit)
        if high >= low:
            ways = high - low + 1
            count += ways
    return count
