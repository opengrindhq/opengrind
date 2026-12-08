def stone_game_ii(piles: list[int]) -> int:
    # Wrong on purpose: each player takes whichever number of piles holds the most stones right now.
    n = len(piles)
    i, m, alice, turn = 0, 1, 0, 0
    while i < n:
        x = max(range(1, min(2 * m, n - i) + 1), key=lambda t: (sum(piles[i:i + t]), -t))
        if turn == 0:
            alice += sum(piles[i:i + x])
        m = max(m, x)
        i += x
        turn ^= 1
    return alice
