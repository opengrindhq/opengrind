def minimize_array_value(nums):
    def fits(target):
        total = 0
        for i, value in enumerate(nums):
            total += value
            if total > target * (i + 1):
                return False
        return True

    low, high = 0, max(nums)
    while low < high:
        mid = (low + high) // 2
        if fits(mid):
            high = mid
        else:
            low = mid + 1
    return low
