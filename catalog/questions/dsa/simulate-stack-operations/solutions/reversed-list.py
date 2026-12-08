def simulate_stack_operations(elements: list[int], operations: list[str]) -> list[int]:
    stack = elements[::-1]
    popped = []
    for op in operations:
        if op == 'pop':
            popped.append(stack.pop())
        elif op.startswith('push '):
            stack.append(int(op[5:]))
    return popped
