def remaining_carrots(n: int, factors: list[int]) -> int:
    # Wrong on purpose: counts each rabbit's carrots and ignores carrots eaten by two rabbits.
    total = 0
    for a in factors:
        jumps = n // a
        total += jumps
    left = n - total
    return left
