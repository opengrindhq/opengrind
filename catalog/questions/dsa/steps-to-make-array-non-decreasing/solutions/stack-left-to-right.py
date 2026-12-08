def total_steps(nums: list[int]) -> int:
    n = len(nums)
    removed_in = [0] * n  # the step in which nums[i] is removed; 0 if it never is
    stack = []            # indices whose removal is still open, to be settled by later values
    for i in range(n):
        wait = 0
        # Anything at or below the current value will be gone before the current value is ever compared to a bigger one.
        while stack and nums[stack[-1]] <= nums[i]:
            wait = max(wait, removed_in[stack.pop()])
        if stack:
            removed_in[i] = wait + 1
        stack.append(i)
    return max(removed_in)
