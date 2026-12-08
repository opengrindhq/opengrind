def concatenated_binary(n):
    # Wrong on purpose: the running value is kept in 32 bits, and the remainder is taken only at the end.
    MOD = 10**9 + 7
    result = 0
    for i in range(1, n + 1):
        result = ((result << i.bit_length()) | i) & 0xFFFFFFFF
    return result % MOD
