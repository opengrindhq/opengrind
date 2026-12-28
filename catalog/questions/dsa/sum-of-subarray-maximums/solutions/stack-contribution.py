def sum_of_maximums(nums: list[int]) -> int:
    n = len(nums)
    # left[i]: how many starts nums[i] can use, back to the nearest value at least as large.
    # right[i]: how many ends it can use, on to the nearest strictly larger value.
    # The tie rule gives each piece exactly one owner: its leftmost largest value.
    left = [0] * n
    right = [0] * n
    stack: list[int] = []
    for i in range(n):
        while stack and nums[stack[-1]] < nums[i]:
            stack.pop()
        before = stack[-1] if stack else -1
        stack.append(i)
        starts = i - before
        left[i] = starts
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and nums[stack[-1]] <= nums[i]:
            stack.pop()
        after = stack[-1] if stack else n
        stack.append(i)
        ends = after - i
        right[i] = ends
    total = 0
    for k in range(n):
        pieces = left[k] * right[k]  # any of its starts with any of its ends
        added = nums[k] * pieces
        total += added
    return total
