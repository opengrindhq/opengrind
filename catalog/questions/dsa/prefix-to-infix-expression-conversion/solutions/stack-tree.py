def prefix_to_infix(expression: str) -> str:
    # Scan right to left: each operator takes the two most recent pieces. The first one popped is its left operand.
    stack: list = []
    for ch in reversed(expression):
        if ch in '+-*/':
            left = stack.pop()
            right = stack.pop()
            stack.append((ch, left, right))
        else:
            stack.append(ch)
    # Write the tree out in order with an explicit list, so long chains never hit the call-stack limit.
    out: list[str] = []
    work: list = [stack[-1]]
    while work:
        item = work.pop()
        if isinstance(item, str):
            out.append(item)
        else:
            op, left, right = item
            work.append(')')
            work.append(right)
            work.append(op)
            work.append(left)
            work.append('(')
    return ''.join(out)
