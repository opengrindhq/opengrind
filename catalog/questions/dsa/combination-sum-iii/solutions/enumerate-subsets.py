from itertools import combinations


def combination_sum3(k: int, n: int) -> list[list[int]]:
    result: list[list[int]] = []
    for digits in combinations(range(1, 10), k):
        total = sum(digits)
        if total == n:
            result.append(list(digits))
    return result
