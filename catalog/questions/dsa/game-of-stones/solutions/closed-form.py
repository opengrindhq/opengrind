def game_of_stones(stones: list[int]) -> list[str]:
    # A pile of three is the only one that loses for the player to move; every other pile wins.
    return ['Second' if n == 3 else 'First' for n in stones]
