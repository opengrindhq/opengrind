from itertools import combinations


def combination_sum3(k: int, n: int) -> list[list[int]]:
    return [list(c) for c in combinations(range(1, 10), k) if sum(c) == n]
