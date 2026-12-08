def reverse_stack(stack):
    # Wrong on purpose: swaps the bottom and the top and leaves the middle alone.
    if len(stack) >= 2:
        stack[0], stack[-1] = stack[-1], stack[0]
