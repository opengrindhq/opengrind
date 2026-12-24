def stone_game(piles: list[int]) -> bool:
    total = sum(piles)
    even_positions = sum(piles[i] for i in range(0, len(piles), 2))
    # The first player can take every pile in the heavier group, and the total is odd, so it is over half.
    return 2 * max(even_positions, total - even_positions) > total
