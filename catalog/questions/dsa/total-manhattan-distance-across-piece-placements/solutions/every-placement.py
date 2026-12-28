from itertools import combinations

MOD = 10**9 + 7


def distance_sum(m: int, n: int, k: int) -> int:
    total = 0
    # Cell number c is in row c // n and column c % n.
    for chosen in combinations(range(m * n), k):
        distances = []
        for first, second in combinations(chosen, 2):
            rows_apart = abs(first // n - second // n)
            columns_apart = abs(first % n - second % n)
            distances.append(rows_apart + columns_apart)
        added = sum(distances)
        total += added
    return total % MOD
