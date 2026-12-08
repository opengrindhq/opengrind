from functools import lru_cache


def stone_game_ii(piles: list[int]) -> int:
    # Wrong on purpose: the limit never grows past 1, so each turn takes only one or two piles.
    n = len(piles)

    @lru_cache(maxsize=None)
    def play(i: int) -> int:
        if i >= n:
            return 0
        top = 0
        for x in range(1, min(2, n - i) + 1):
            top = max(top, sum(piles[i:i + x]) + sum(piles[i + x:]) - play(i + x))
        return top

    return play(0)
