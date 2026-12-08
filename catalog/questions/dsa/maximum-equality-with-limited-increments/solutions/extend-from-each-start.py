def max_equal_length(a: list[int], x: int) -> int:
    best = 0
    for left in range(len(a)):
        high = 0
        total = 0
        for right in range(left, len(a)):
            high = max(high, a[right])
            total += a[right]
            if (right - left + 1) * high - total > x:
                break
            best = max(best, right - left + 1)
    return best
