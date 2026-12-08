def minimum_steps(s: str) -> int:
    # wrong: each black ball walks to the right end on its own, ignoring the others
    n = len(s)
    return sum(n - 1 - i for i, ball in enumerate(s) if ball == "1")
