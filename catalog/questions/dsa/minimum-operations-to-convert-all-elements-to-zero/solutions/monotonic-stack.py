def min_operations(nums: list[int]) -> int:
    stack: list[int] = []
    ops = 0
    for x in nums:
        while stack and stack[-1] > x:
            stack.pop()
        if x == 0:
            continue
        if not stack or stack[-1] < x:
            ops += 1
            stack.append(x)
    return ops
