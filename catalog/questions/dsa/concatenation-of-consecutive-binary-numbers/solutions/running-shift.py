def concatenated_binary(n):
    MOD = 10**9 + 7
    result = 0
    for i in range(1, n + 1):
        result = ((result << i.bit_length()) | i) % MOD
    return result
