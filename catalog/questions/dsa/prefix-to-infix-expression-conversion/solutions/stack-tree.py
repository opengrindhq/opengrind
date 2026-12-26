def prefix_to_infix(expression: str) -> str:
    # Read right to left: each operator takes the top two pieces. The first one popped is its left operand.
    stack: list = []
    for ch in reversed(expression):
        if ch in '+-*/':
            left = stack.pop()
            right = stack.pop()
            stack.append((ch, left, right))
        else:
            stack.append(ch)
    # Write the last piece out in order. The to-write list replaces recursion, so long chains never hit the call-stack limit.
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
