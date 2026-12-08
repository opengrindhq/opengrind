def simulate_stack_operations(elements: list[int], operations: list[str]) -> list[int]:
    # Wrong on purpose: the last element is treated as the top.
    stack = list(elements)
    popped = []
    for op in operations:
        if op == 'pop':
            popped.append(stack.pop())
        elif op.startswith('push '):
            stack.append(int(op[5:]))
    return popped
