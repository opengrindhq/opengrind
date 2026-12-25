def closest_primes(left: int, right: int) -> list[int]:
    # Wrong on purpose: the flags stop one short of right, so right is never treated as a prime.
    limit = right - 1
    is_prime = [True] * (limit + 1)
    is_prime[0] = False
    is_prime[1] = False
    p = 2
    while p * p <= limit:
        if is_prime[p]:
            square = p * p
            for multiple in range(square, limit + 1, p):
                is_prime[multiple] = False
        p += 1
    best = [-1, -1]
    best_gap = None
    previous = None
    for number in range(left, limit + 1):
        if not is_prime[number]:
            continue
        if previous is not None:
            gap = number - previous
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [previous, number]
        previous = number
    return best
