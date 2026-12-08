def count_binary_strings(n: int) -> int:
    MOD = 10**9 + 7
    # Counts for length 1: the strings 0 and 1.
    ending_zero, ending_one = 1, 1
    for _ in range(n - 1):
        ending_zero, ending_one = (ending_zero + ending_one) % MOD, ending_zero
    return (ending_zero + ending_one) % MOD
