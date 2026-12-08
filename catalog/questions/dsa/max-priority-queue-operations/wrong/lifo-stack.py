def max_priority_queue_pops(kinds: list[int], values: list[int]) -> list[int]:
    # Wrong on purpose: a pop reports the value pushed last, as a stack would.
    stack = []
    out = []
    for kind, x in zip(kinds, values):
        if kind == 1:
            stack.append(x)
        elif stack:
            out.append(stack.pop())
        else:
            out.append(-1)
    return out
