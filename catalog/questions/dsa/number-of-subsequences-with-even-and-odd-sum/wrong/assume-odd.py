def count_even_odd_sums(arr: list[int]) -> list[int]:
    # Wrong on purpose: assumes an odd element always exists, so it never handles an all-even array.
    MOD = 10**9 + 7
    half = pow(2, len(arr) - 1, MOD)
    return [(half - 1) % MOD, half]
