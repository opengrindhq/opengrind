def min_steps(n: int) -> int:
    # Wrong on purpose: halve whenever even, else divide by 3 when possible, else subtract 1.
    steps = 0
    while n > 1:
        if n % 2 == 0:
            n //= 2
        elif n % 3 == 0:
            n //= 3
        else:
            n -= 1
        steps += 1
    return steps
