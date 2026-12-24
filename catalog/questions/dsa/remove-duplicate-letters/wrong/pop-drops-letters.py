def remove_duplicate_letters(s):
    # Wrong on purpose: pops a bigger letter without checking whether it appears again later.
    stack = []
    on_stack = set()
    for i, ch in enumerate(s):
        if ch in on_stack:
            continue
        while stack and stack[-1] > ch:
            popped = stack.pop()
            on_stack.remove(popped)
        stack.append(ch)
        on_stack.add(ch)
    return "".join(stack)
