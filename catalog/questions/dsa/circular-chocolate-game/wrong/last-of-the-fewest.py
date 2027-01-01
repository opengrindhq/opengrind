def chocolate_winner(stacks: list[int]) -> str:
    # Wrong on purpose: <= keeps the last of the stacks tied for fewest, but the pointer meets the first of them sooner.
    first = 0
    fewest = stacks[0]
    for i in range(1, len(stacks)):
        if stacks[i] <= fewest:
            first = i
            fewest = stacks[i]
    turn = fewest * len(stacks) + first
    return 'Alice' if turn % 2 == 1 else 'Bob'
