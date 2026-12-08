def remove_duplicate_letters(s):
    # Wrong on purpose: pops a bigger letter without checking whether it appears again later.
    stack = []
    on_stack = set()
    for ch in s:
        if ch in on_stack:
            continue
        while stack and stack[-1] > ch:
            on_stack.discard(stack.pop())
        stack.append(ch)
        on_stack.add(ch)
    return "".join(stack)
