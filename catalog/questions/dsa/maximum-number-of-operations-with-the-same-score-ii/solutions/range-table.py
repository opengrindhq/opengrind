def max_operations(nums):
    n = len(nums)
    best = 0
    scores = {nums[0] + nums[1], nums[-2] + nums[-1], nums[0] + nums[-1]}
    for score in scores:
        # Parts that remain have the same parity as the whole array. Parts of length 0 or 1 allow no removal.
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
                if nums[left] + nums[right] == score:
                    count = max(count, 1 + prev[left + 1])
                cur[left] = count
            prev = cur
        best = max(best, prev[0])
    return best
