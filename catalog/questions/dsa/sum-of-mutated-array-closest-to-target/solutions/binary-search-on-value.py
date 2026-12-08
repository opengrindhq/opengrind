def find_best_value(arr: list[int], target: int) -> int:
    def total_at(value: int) -> int:
        return sum(min(a, value) for a in arr)

    # The smallest value whose total reaches the target, or the largest value if none does.
    low, high = 0, max(arr)
    while low < high:
        mid = (low + high) // 2
        if total_at(mid) >= target:
            high = mid
        else:
            low = mid + 1
    # The value just below may be just as close, and then the smaller one wins.
    if low > 0 and abs(total_at(low - 1) - target) <= abs(total_at(low) - target):
        return low - 1
    return low
