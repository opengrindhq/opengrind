from itertools import combinations


def check_powers_of_three(n: int) -> bool:
    powers = []
    p = 1
    while p <= n:
        powers.append(p)
        p *= 3
    for r in range(len(powers) + 1):
        for chosen in combinations(powers, r):
            if sum(chosen) == n:
                return True
    return False
