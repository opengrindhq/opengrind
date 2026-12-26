def sort_stack(stack: list[int]) -> None:
    if not stack:
        return
    top = stack.pop()
    sort_stack(stack)
    insert_sorted(stack, top)


def insert_sorted(stack: list[int], value: int) -> None:
    # The stack is sorted with its smallest value on top, so value stops above the first top that is at least as large.
    fits = not stack or stack[-1] >= value
    if fits:
        stack.append(value)
        return
    lifted = stack.pop()
    insert_sorted(stack, value)
    stack.append(lifted)
