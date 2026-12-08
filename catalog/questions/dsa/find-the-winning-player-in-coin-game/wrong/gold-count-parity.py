def winning_player(x: int, y: int) -> str:
    # Wrong on purpose: assumes the 10 coins never limit the number of turns.
    return "Alice" if x % 2 == 1 else "Bob"
