def reverse_parentheses(s: str) -> str:
    stack = [[]]
    for ch in s:
        if ch == "(":
            stack.append([])
        elif ch == ")":
            done = stack.pop()
            done.reverse()
            stack[-1].extend(done)
        else:
            stack[-1].append(ch)
    return "".join(stack[0])
