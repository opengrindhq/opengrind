def closest_primes(left: int, right: int) -> list[int]:
    # is_prime[k] stays True until a smaller prime that divides k strikes it out.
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

    # Only neighbouring primes can be closest, so compare each prime with the one before it.
    # A strictly smaller gap is needed to replace the best pair, which keeps the first pair with that gap.
    best = [-1, -1]
    best_gap = None
    previous = None
    for number in range(left, right + 1):
        if not is_prime[number]:
            continue
        if previous is not None:
            gap = number - previous
            if best_gap is None or gap < best_gap:
                best_gap = gap
                best = [previous, number]
        previous = number
    return best
