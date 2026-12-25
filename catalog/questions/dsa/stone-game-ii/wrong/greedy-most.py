def stone_game_ii(piles: list[int]) -> int:
    # Wrong on purpose: each player takes whichever number of piles holds the most stones right now.
    n = len(piles)
    i, m, turn = 0, 1, 0
    scores = [0, 0]  # Alice's stones, then Bob's
    while i < n:
        reach = min(2 * m, n - i)
        x = max(range(1, reach + 1), key=lambda t: (sum(piles[i:i + t]), -t))
        taken = sum(piles[i:i + x])
        scores[turn] += taken
        m = max(m, x)
        i += x
        turn ^= 1
    return scores[0]
