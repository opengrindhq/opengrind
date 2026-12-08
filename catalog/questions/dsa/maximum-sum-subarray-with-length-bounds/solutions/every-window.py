def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    n = len(profit)
    best = None
    for start in range(n):
        for length in range(low, high + 1):
            if start + length > n:
                break
            total = sum(profit[start:start + length])
            if best is None or total > best:
                best = total
    return best
