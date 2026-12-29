def distinct_averages(nums: list[int]) -> int:
    n = len(nums)
    taken = [False] * n
    averages = set()
    for _ in range(n // 2):
        low_at = high_at = -1
        for i in range(n):
            if taken[i]:
                continue
            if low_at < 0 or nums[i] < nums[low_at]:
                low_at = i
            # A tie goes to the later position, so equal values still give two positions.
            if high_at < 0 or nums[i] >= nums[high_at]:
                high_at = i
        low, high = nums[low_at], nums[high_at]
        taken[low_at] = taken[high_at] = True
        average = (low + high) / 2
        averages.add(average)
    return len(averages)
