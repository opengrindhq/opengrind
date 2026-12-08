def stone_game(piles: list[int]) -> bool:
    # Mistake: assumes the first player always takes the even positions, never the odd ones.
    return 2 * sum(piles[0::2]) > sum(piles)
