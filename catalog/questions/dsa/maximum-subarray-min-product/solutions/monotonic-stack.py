def max_sum_min_product(nums: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + x

    # For each value, the widest span in which every value is at least as large.
    left = [0] * n
    right = [0] * n
    stack = []
    for i in range(n):
        while stack and nums[stack[-1]] >= nums[i]:
            stack.pop()
        left[i] = stack[-1] + 1 if stack else 0
        stack.append(i)

    stack = []
    for i in range(n - 1, -1, -1):
        while stack and nums[stack[-1]] >= nums[i]:
            stack.pop()
        right[i] = stack[-1] - 1 if stack else n - 1
        stack.append(i)

    best = 0
    for i in range(n):
        span_sum = prefix[right[i] + 1] - prefix[left[i]]
        best = max(best, nums[i] * span_sum)
    return best % MOD
