def is_prime(x: int) -> bool:
    # Wrong on purpose: treats 1 as prime.
    if x < 1:
        return False
    d = 2
    while d * d <= x:
        if x % d == 0:
            return False
        d += 1
    return True


def smallest_addition_to_prime(values: list[int]) -> int:
    total = sum(values)
    gap = 0
    while not is_prime(total + gap):
        gap += 1
    return gap
