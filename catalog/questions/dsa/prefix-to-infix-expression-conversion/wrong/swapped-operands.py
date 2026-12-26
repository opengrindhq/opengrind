def prefix_to_infix(expression: str) -> str:
    # Wrong on purpose: the first piece popped is the left operand, but it is written on the right.
    stack: list[str] = []
    for ch in reversed(expression):
        if ch in '+-*/':
            first = stack.pop()
            second = stack.pop()
            stack.append('(' + second + ch + first + ')')
        else:
            stack.append(ch)
    return stack[-1]
