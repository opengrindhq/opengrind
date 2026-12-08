def max_equal_length(a: list[int], x: int) -> int:
    # Wrong on purpose: the run is priced as if every element had to reach the value at its right end.
    best = 0
    left = 0
    total = 0
    for right in range(len(a)):
        total += a[right]
        while (right - left + 1) * a[right] - total > x:
            total -= a[left]
            left += 1
        best = max(best, right - left + 1)
    return best
