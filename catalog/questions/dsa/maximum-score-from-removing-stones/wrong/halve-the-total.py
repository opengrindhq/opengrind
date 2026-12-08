def maximum_score(a: int, b: int, c: int) -> int:
    # Wrong on purpose: every point uses two stones, so half of all the stones is taken as the score.
    return (a + b + c) // 2
