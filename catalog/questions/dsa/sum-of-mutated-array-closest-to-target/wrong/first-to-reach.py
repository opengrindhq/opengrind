def find_best_value(arr: list[int], target: int) -> int:
    # Wrong on purpose: returns the first value whose total reaches the target, never checking the value below.
    def total_at(value: int) -> int:
        return sum(min(a, value) for a in arr)

    low, high = 0, max(arr)
    while low < high:
        mid = (low + high) // 2
        if total_at(mid) >= target:
            high = mid
        else:
            low = mid + 1
    return low
