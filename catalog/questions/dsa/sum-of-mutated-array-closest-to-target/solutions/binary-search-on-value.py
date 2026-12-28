def find_best_value(arr: list[int], target: int) -> int:
    def total_at(value: int) -> int:
        return sum(min(a, value) for a in arr)

    # Find the smallest value whose total reaches the target, or the largest number if none does.
    low, high = 0, max(arr)
    while low < high:
        mid = (low + high) // 2
        total = total_at(mid)
        if total >= target:
            high = mid
        else:
            low = mid + 1
    # The value just below may be closer, or just as close, and then the smaller one wins.
    if low > 0:
        below = total_at(low - 1)
        below_gap = abs(below - target)
        at_low = total_at(low)
        low_gap = abs(at_low - target)
        if below_gap <= low_gap:
            return low - 1
    return low
