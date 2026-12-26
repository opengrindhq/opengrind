def total_steps(nums: list[int]) -> int:
    n = len(nums)
    removed_in = [0] * n  # the step in which nums[i] is removed; 0 if it never is
    stack = []            # indices of elements a later one may still have to wait for, or be removed by
    for i in range(n):
        wait = 0
        # An element that is not bigger can't remove nums[i], and it goes before nums[i] does.
        while stack and nums[stack[-1]] <= nums[i]:
            top = stack.pop()
            wait = max(wait, removed_in[top])
        if stack:
            removed_in[i] = wait + 1
        stack.append(i)
    return max(removed_in)
