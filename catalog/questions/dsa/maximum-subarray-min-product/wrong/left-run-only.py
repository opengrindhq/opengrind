def max_sum_min_product(nums: list[int]) -> int:
    # Wrong on purpose: each value's run only grows to the left, so it stops at the value itself.
    MOD = 10**9 + 7
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = 0
    stack = []
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] >= x:
            stack.pop()
        start = stack[-1] + 1 if stack else 0
        best = max(best, x * (prefix[i + 1] - prefix[start]))
        stack.append(i)
    return best % MOD
