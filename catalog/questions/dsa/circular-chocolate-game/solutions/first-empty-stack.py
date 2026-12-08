def chocolate_winner(stacks: list[int]) -> str:
    fewest = min(stacks)
    first = stacks.index(fewest)
    turn = fewest * len(stacks) + first
    return 'Alice' if turn % 2 == 1 else 'Bob'
