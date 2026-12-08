def total_steps(nums: list[int]) -> int:
    # Wrong on purpose: the removal step of the last popped element is used, not the largest.
    n = len(nums)
    removed_in = [0] * n
    stack = []
    for i in range(n):
        wait = 0
        while stack and nums[stack[-1]] <= nums[i]:
            wait = removed_in[stack.pop()]
        if stack:
            removed_in[i] = wait + 1
        stack.append(i)
    return max(removed_in)
