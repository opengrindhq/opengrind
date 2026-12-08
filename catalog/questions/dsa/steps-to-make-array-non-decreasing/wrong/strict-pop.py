def total_steps(nums: list[int]) -> int:
    # Wrong on purpose: only strictly smaller values are popped, so an equal neighbour is treated as a removal.
    n = len(nums)
    removed_in = [0] * n
    stack = []
    for i in range(n):
        wait = 0
        while stack and nums[stack[-1]] < nums[i]:
            wait = max(wait, removed_in[stack.pop()])
        if stack:
            removed_in[i] = wait + 1
        stack.append(i)
    return max(removed_in)
