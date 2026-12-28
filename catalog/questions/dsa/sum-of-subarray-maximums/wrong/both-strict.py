def sum_of_maximums(nums: list[int]) -> int:
    # Wrong on purpose: both sides stop only at strictly bigger values, so ties claim the same pieces.
    n = len(nums)
    left = [0] * n
    right = [0] * n
    stack = []
    for i in range(n):
        while stack and nums[stack[-1]] <= nums[i]:
            stack.pop()
        left[i] = i - (stack[-1] if stack else -1)
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and nums[stack[-1]] <= nums[i]:
            stack.pop()
        right[i] = (stack[-1] if stack else n) - i
        stack.append(i)
    total = 0
    for k in range(n):
        pieces = left[k] * right[k]
        added = nums[k] * pieces
        total += added
    return total
