def max_operations(nums):
    # Wrong on purpose: the first and last numbers are never removed together.
    n = len(nums)
    best = 0
    for score in {nums[0] + nums[1], nums[-2] + nums[-1]}:
        prev = [0] * (n + 1)
        for length in range(2 + n % 2, n + 1, 2):
            cur = [0] * (n + 1)
            for left in range(n - length + 1):
                right = left + length - 1
                count = 0
                if nums[left] + nums[left + 1] == score:
                    count = max(count, 1 + prev[left + 2])
                if nums[right - 1] + nums[right] == score:
                    count = max(count, 1 + prev[left])
                cur[left] = count
            prev = cur
        best = max(best, prev[0])
    return best
