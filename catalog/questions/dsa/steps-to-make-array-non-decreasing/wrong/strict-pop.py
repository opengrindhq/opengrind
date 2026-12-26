def total_steps(nums: list[int]) -> int:
    # Wrong on purpose: only strictly smaller elements are popped, so an equal one is treated as if it could remove the next.
    n = len(nums)
    removed_in = [0] * n
    stack = []
    for i in range(n):
        wait = 0
        while stack and nums[stack[-1]] < nums[i]:
            top = stack.pop()
            wait = max(wait, removed_in[top])
        if stack:
            removed_in[i] = wait + 1
        stack.append(i)
    return max(removed_in)
