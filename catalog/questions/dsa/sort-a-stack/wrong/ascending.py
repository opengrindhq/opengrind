def sort_stack(stack: list[int]) -> None:
    # Wrong on purpose: the comparison is flipped, so the smallest value ends up at the bottom.
    if not stack:
        return
    top = stack.pop()
    sort_stack(stack)
    insert_sorted(stack, top)


def insert_sorted(stack: list[int], value: int) -> None:
    if not stack or stack[-1] <= value:
        stack.append(value)
        return
    top = stack.pop()
    insert_sorted(stack, value)
    stack.append(top)
