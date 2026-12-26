def set_game_winner(values: list[int]) -> str:
    # Wrong on purpose: counts the total moves as if the gcd were always 1.
    moves = max(values) - len(values)
    return "Alice" if moves % 2 == 1 else "Bob"
