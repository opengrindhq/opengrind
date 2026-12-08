def num_of_ways(n: int) -> int:
    MOD = 10**9 + 7
    # Counts for one row: rows of two colors (like R Y R) and rows of three colors (like R Y G).
    two, three = 6, 6
    for _ in range(n - 1):
        two, three = (3 * two + 2 * three) % MOD, (2 * two + 2 * three) % MOD
    return (two + three) % MOD
