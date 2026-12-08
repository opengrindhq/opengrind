def stone_game_ii(piles: list[int]) -> int:
    n = len(piles)

    def play(i: int, m: int) -> int:
        # The most stones the player to move gets from pile i onward, with no memory of earlier turns.
        if i >= n:
            return 0
        top = 0
        for x in range(1, min(2 * m, n - i) + 1):
            top = max(top, sum(piles[i:i + x]) + sum(piles[i + x:]) - play(i + x, max(m, x)))
        return top

    return play(0, 1)
