def mct_from_leaf_values(arr):
    stack = [float("inf")]
    result = 0
    for a in arr:
        while stack[-1] <= a:
            mid = stack.pop()
            result += mid * min(stack[-1], a)
        stack.append(a)
    while len(stack) > 2:
        result += stack.pop() * stack[-1]
    return result
