def stone_game_ii(piles: list[int]) -> int:
    n = len(piles)

    def play(i: int, m: int) -> int:
        # The most stones the player to move gets from pile i onward, with no memory of earlier turns.
        if i >= n:
            return 0
        rest = sum(piles[i:])
        top = 0
        for x in range(1, min(2 * m, n - i) + 1):
            theirs = play(i + x, max(m, x))  # what the other player then gets
            mine = rest - theirs
            top = max(top, mine)
        return top

    return play(0, 1)
