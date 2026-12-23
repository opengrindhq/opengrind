def three_sum_closest(nums, target):
    values = sorted(nums)
    n = len(values)
    best = values[0] + values[1] + values[2]
    best_gap = abs(best - target)
    for i in range(n - 2):
        left, right = i + 1, n - 1
        while left < right:
            total = values[i] + values[left] + values[right]
            gap = abs(total - target)
            if gap < best_gap:
                best, best_gap = total, gap
            if total < target:
                left += 1
            elif total > target:
                right -= 1
            else:
                return total
    return best
