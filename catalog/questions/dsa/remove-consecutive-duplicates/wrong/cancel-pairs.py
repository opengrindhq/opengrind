def remove_consecutive_duplicates(s: str) -> str:
    # Wrong on purpose: treat a matching pair as cancelling out, as in the bracket-style problems.
    stack = []
    for ch in s:
        if stack and stack[-1] == ch:
            stack.pop()
        else:
            stack.append(ch)
    return "".join(stack)
