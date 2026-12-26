def closest_primes(left: int, right: int) -> list[int]:
    # Wrong on purpose: an equal gap replaces the best pair, so the last pair with the smallest gap wins.
    is_prime = [True] * (right + 1)
    is_prime[0] = False
    is_prime[1] = False
    p = 2
    while p * p <= right:
        if is_prime[p]:
            square = p * p
            for multiple in range(square, right + 1, p):
                is_prime[multiple] = False
        p += 1
    best = [-1, -1]
    best_gap = None
    previous = None
    for number in range(left, right + 1):
        if not is_prime[number]:
            continue
        if previous is not None:
            gap = number - previous
            if best_gap is None or gap <= best_gap:
                best_gap = gap
                best = [previous, number]
        previous = number
    return best
