from itertools import combinations


def check_powers_of_three(n: int) -> bool:
    # Only powers no larger than n can be part of the sum.
    powers = []
    p = 1
    while p <= n:
        powers.append(p)
        p *= 3
    # Try every set of them, smallest sets first.
    for r in range(len(powers) + 1):
        for chosen in combinations(powers, r):
            total = sum(chosen)
            if total == n:
                return True
    return False
