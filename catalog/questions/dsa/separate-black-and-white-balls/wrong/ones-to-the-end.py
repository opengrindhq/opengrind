def minimum_steps(s: str) -> int:
    # wrong: adds up each black ball's distance to the end, as if no other black ball stood there
    n = len(s)
    return sum(n - 1 - i for i, ball in enumerate(s) if ball == "1")
