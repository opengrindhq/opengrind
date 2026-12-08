def max_fruit(fruits: list[int], seconds: int) -> int:
    # Wrong on purpose: only runs that stay inside the list, never wrapping from the last tree to the first.
    n = len(fruits)
    k = min(seconds, n)
    best = 0
    for start in range(n - k + 1):
        best = max(best, sum(fruits[start:start + k]))
    return best
