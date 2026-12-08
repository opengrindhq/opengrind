def game_of_stones(stones: list[int]) -> list[str]:
    # Wrong on purpose: guesses that every multiple of three loses, from seeing that three loses.
    return ['Second' if n % 3 == 0 else 'First' for n in stones]
