def is_prime(x: int) -> bool:
    if x < 2:
        return False
    i = 2
    while i * i <= x:
        if x % i == 0:
            return False
        i += 1
    return True


def closest_primes(n: int) -> list[int]:
    closest = []
    best = n + 1  # farther from n than 2 can be
    x = 2
    while x - n <= best:  # past n, a number farther than the best can't win
        gap = abs(x - n)
        prime = is_prime(x)
        if prime and gap < best:
            closest = [x]
            best = gap
        elif prime:
            closest.append(x)
        x += 1
    return closest
