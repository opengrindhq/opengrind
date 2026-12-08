def game_of_stones(stones: list[int]) -> list[str]:
    # Wrong on purpose: treats a single stone as a loss for the player to move.
    return ['Second' if n in (1, 3) else 'First' for n in stones]
