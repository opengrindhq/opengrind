from itertools import combinations


def count_good_arrays(n, m, k):
    MOD = 10**9 + 7
    total = 0
    # copies: the k positions, from 2 to n, that repeat the value before them.
    for copies in combinations(range(2, n + 1), k):
        # options: how many values each position can take.
        options = [m] + [m - 1] * (n - 1)
        for position in copies:
            options[position - 1] = 1
        fills = 1
        for choices in options:
            fills = fills * choices % MOD
        total = (total + fills) % MOD
    return total
