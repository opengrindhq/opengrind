def min_steps(n: int) -> int:
    # Wrong on purpose: strips the factors 2 and 3, then counts whatever is left over as one piece.
    total = 0
    for f in (2, 3):
        while n % f == 0:
            total += f
            n //= f
    if n > 1:
        total += n
    return total
