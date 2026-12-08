def is_valid(s: str) -> bool:
    stack = []
    for ch in s:
        stack.append(ch)
        if len(stack) >= 3 and stack[-3] == "a" and stack[-2] == "b" and stack[-1] == "c":
            del stack[-3:]
    return not stack
