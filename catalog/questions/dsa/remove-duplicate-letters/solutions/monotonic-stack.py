def remove_duplicate_letters(s: str) -> str:
    last = {ch: i for i, ch in enumerate(s)}  # where each letter appears for the last time
    stack = []  # the answer so far
    on_stack = set()
    for i, ch in enumerate(s):
        if ch in on_stack:
            continue
        # A bigger letter makes room only if a copy of it is still ahead.
        while stack and stack[-1] > ch and last[stack[-1]] > i:
            popped = stack.pop()
            on_stack.remove(popped)
        stack.append(ch)
        on_stack.add(ch)
    return "".join(stack)
