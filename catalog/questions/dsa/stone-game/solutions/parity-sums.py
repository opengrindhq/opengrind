def stone_game(piles: list[int]) -> bool:
    total = sum(piles)
    even_positions = sum(piles[0::2])
    # The first player can take every pile in the heavier group, and the total is odd, so it is over half.
    return 2 * max(even_positions, total - even_positions) > total
