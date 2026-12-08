def validate_stack_sequences(pushed: list[int], popped: list[int]) -> bool:
    # Wrong on purpose: after each push, removes at most one value.
    stack = []
    next_pop = 0
    for value in pushed:
        stack.append(value)
        if stack and stack[-1] == popped[next_pop]:
            stack.pop()
            next_pop += 1
    return next_pop == len(popped)
