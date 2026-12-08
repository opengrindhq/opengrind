def three_sum_closest(nums, target):
    # Wrong on purpose: the scan stops once the pointers touch, so the last adjacent pair is never measured.
    values = sorted(nums)
    n = len(values)
    best = values[0] + values[1] + values[2]
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left + 1 < right:
            total = values[i] + values[left] + values[right]
            if abs(total - target) < abs(best - target):
                best = total
            if total < target:
                left += 1
            elif total > target:
                right -= 1
            else:
                return total
    return best
