def chocolate_winner(stacks: list[int]) -> str:
    left = list(stacks)
    pointer = 0
    turn = 0
    while True:
        if left[pointer] == 0:
            return 'Alice' if turn % 2 == 1 else 'Bob'
        left[pointer] -= 1
        turn += 1
        pointer = (pointer + 1) % len(left)
