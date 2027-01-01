def chocolate_winner(stacks: list[int]) -> str:
    first = 0
    fewest = stacks[0]
    for i in range(1, len(stacks)):
        if stacks[i] < fewest:
            first = i
            fewest = stacks[i]
    lap_turns = fewest * len(stacks)
    turn = lap_turns + first
    winner = 'Alice' if turn % 2 == 1 else 'Bob'
    return winner
