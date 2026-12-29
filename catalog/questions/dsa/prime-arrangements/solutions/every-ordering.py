from itertools import permutations


def num_prime_arrangements(n: int) -> int:
    MOD = 10**9 + 7
    count = 0
    for order in permutations(range(1, n + 1)):
        fits = True
        for position in range(1, n + 1):
            number = order[position - 1]
            if is_prime(number) and not is_prime(position):  # one misplaced prime is enough
                fits = False
                break
        if fits:
            count += 1
    return count % MOD


def is_prime(x: int) -> bool:
    if x < 2:
        return False
    for d in range(2, int(x ** 0.5) + 1):
        if x % d == 0:
            return False
    return True
