def winner_of_game(colors: str) -> bool:
    pieces = list(colors)
    turn = 0  # 0 is Alice, 1 is Bob
    while True:
        mine = "A" if turn == 0 else "B"
        found = -1
        for i in range(1, len(pieces) - 1):
            if pieces[i - 1] == pieces[i] == pieces[i + 1] == mine:
                found = i
                break
        if found < 0:
            # The player to move has no legal removal and loses.
            return turn == 1
        del pieces[found]
        turn ^= 1
