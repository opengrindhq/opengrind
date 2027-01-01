def count_binary_strings(n: int) -> int:
    MOD = 10**9 + 7
    # Counts for length 1: the strings 0 and 1.
    ending_zero, ending_one = 1, 1
    for length in range(2, n + 1):
        new_zero = (ending_zero + ending_one) % MOD
        new_one = ending_zero
        ending_zero, ending_one = new_zero, new_one
    total = (ending_zero + ending_one) % MOD
    return total
