def validate_stack_sequences(pushed: list[int], popped: list[int]) -> bool:
    stack = []
    next_pop = 0
    for value in pushed:
        stack.append(value)
        # Remove as soon as the top is the value the popped list wants next.
        while stack and stack[-1] == popped[next_pop]:
            stack.pop()
            next_pop += 1
    return next_pop == len(popped)
