def redundant_brackets(s: str) -> bool:
    stack = []
    for c in s:
        if c != ')':
            stack.append(c)
            continue
        has_op = False
        while stack[-1] != '(':
            if stack.pop() in '+-*/':
                has_op = True
        stack.pop()
        if not has_op:
            return True
        stack.append('x')
    return False
