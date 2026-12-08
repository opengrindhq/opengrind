def winning_player(x: int, y: int) -> str:
    # Each turn takes one 75 coin and four 10 coins, so the number of turns is fixed in advance.
    turns = min(x, y // 4)
    return "Alice" if turns % 2 == 1 else "Bob"
