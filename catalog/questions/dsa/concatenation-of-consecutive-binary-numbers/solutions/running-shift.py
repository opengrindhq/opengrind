def concatenated_binary(n):
    MOD = 10**9 + 7
    result = 0
    for i in range(1, n + 1):
        width = i.bit_length()
        shifted = result << width
        result = (shifted | i) % MOD
    return result
