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
    if is_prime(n):
        return [n]
    low = n - 1
    while low >= 2 and not is_prime(low):
        low -= 1
    high = n + 1
    while not is_prime(high):
        high += 1
    if low < 2:
        return [high]
    down, up = n - low, high - n
    if down < up:
        return [low]
    if up < down:
        return [high]
    return [low, high]
