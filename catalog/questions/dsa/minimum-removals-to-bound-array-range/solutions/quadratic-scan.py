def min_removals(arr: list[int], k: int) -> int:
    values = sorted(arr)
    n = len(values)
    best = 0
    for left in range(n):
        for right in range(left, n):
            # How far the value at right is above the start.
            above = values[right] - values[left]
            if above > k:
                break
            kept = right - left + 1
            best = max(best, kept)
    return n - best
