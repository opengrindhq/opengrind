def max_equal_length(a: list[int], x: int) -> int:
    # Wrong on purpose: the run is priced as if every element had to reach the value at its right end.
    left = 0
    total = 0
    best = 0
    for right, target in enumerate(a):
        total += target
        size = right - left + 1
        cost = size * target - total
        while cost > x:
            total -= a[left]
            left += 1
            size -= 1
            cost = size * target - total
        best = max(best, size)
    return best
