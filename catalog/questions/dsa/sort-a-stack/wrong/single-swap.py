def sort_stack(stack: list[int]) -> None:
    # Wrong on purpose: the removed value is placed by one swap with the top, never deeper.
    if not stack:
        return
    top = stack.pop()
    sort_stack(stack)
    insert_once(stack, top)


def insert_once(stack: list[int], value: int) -> None:
    if not stack or stack[-1] >= value:
        stack.append(value)
        return
    top = stack.pop()
    stack.append(value)
    stack.append(top)
