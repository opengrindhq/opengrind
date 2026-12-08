def remaining_carrots(n: int, factors: list[int]) -> int:
    # Wrong on purpose: counts each rabbit's carrots and ignores carrots eaten by two rabbits.
    eaten = sum(n // a for a in factors)
    return n - eaten
