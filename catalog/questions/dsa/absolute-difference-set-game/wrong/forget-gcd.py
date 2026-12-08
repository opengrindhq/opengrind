def set_game_winner(values: list[int]) -> str:
    # Wrong on purpose: counts the total moves as if the common factor were 1.
    moves = max(values) - len(values)
    return "Alice" if moves % 2 == 1 else "Bob"
