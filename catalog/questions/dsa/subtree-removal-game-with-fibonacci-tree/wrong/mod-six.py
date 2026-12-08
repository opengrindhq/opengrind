def can_alice_win(n: int) -> bool:
    # Wrong on purpose: applies a remainder pattern from a similar game.
    return n % 6 != 1
