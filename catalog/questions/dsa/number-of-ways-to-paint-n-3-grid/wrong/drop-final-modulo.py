def num_of_ways(n: int) -> int:
    # Wrong on purpose: both counts are reduced at every row, but their sum is returned without a final reduction.
    MOD = 10**9 + 7
    two, three = 6, 6
    for _ in range(n - 1):
        two, three = (3 * two + 2 * three) % MOD, (2 * two + 2 * three) % MOD
    return two + three
