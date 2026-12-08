def min_final_length(values: list[int]) -> int:
    # Wrong on purpose: merge greedily from the left as soon as the top of the stack matches.
    stack = []
    for v in values:
        while stack and stack[-1] == v:
            v += stack.pop()
        stack.append(v)
    return len(stack)
