def reverse_stack(stack):
    if len(stack) <= 1:
        return
    top = stack.pop()
    reverse_stack(stack)
    insert_at_bottom(stack, top)


def insert_at_bottom(stack, value):
    if not stack:
        stack.append(value)
        return
    above = stack.pop()
    insert_at_bottom(stack, value)
    stack.append(above)
