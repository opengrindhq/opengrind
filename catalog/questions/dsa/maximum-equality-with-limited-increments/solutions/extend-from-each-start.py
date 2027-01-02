def max_equal_length(a: list[int], x: int) -> int:
    best = 0
    for left in range(len(a)):
        high = 0
        total = 0
        size = 0  # the longest run from this start that fits the budget
        for right in range(left, len(a)):
            high = max(high, a[right])
            total += a[right]
            cost = (right - left + 1) * high - total
            if cost > x:
                break  # a longer run never costs less
            size = right - left + 1
        best = max(best, size)
    return best
