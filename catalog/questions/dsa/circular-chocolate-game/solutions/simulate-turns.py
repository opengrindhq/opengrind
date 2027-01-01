def chocolate_winner(stacks: list[int]) -> str:
    left = list(stacks)
    pointer = 0
    turn = 0
    while True:
        player = 'Alice' if turn % 2 == 0 else 'Bob'
        if left[pointer] == 0:
            return 'Bob' if player == 'Alice' else 'Alice'
        left[pointer] -= 1
        turn += 1
        pointer = (pointer + 1) % len(left)
