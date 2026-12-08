def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: cancel adjacent pairs, as in the stack version of removing adjacent duplicates.
    stack = []
    for ch in s:
        if stack and stack[-1] == ch:
            stack.pop()
        else:
            stack.append(ch)
    return ''.join(stack)
