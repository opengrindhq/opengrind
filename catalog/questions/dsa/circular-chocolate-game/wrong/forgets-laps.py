def chocolate_winner(stacks: list[int]) -> str:
    # Wrong on purpose: ignores how many laps the pointer makes before the first empty stack.
    first = stacks.index(min(stacks))
    return 'Bob' if first % 2 == 0 else 'Alice'
