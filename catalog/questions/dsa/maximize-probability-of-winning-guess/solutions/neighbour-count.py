def best_guess(n: int, rival: int) -> int:
    # Wins for the number just below the rival's number, and for the number just above it.
    below = rival - 1 if rival > 1 else -1
    above = n - rival if rival < n else -1
    if below < 0 and above < 0:
        return 1
    return rival - 1 if below >= above else rival + 1
