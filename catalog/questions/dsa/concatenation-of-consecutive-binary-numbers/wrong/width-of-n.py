def concatenated_binary(n):
    # Wrong on purpose: every piece is padded to the width of n.
    MOD = 10**9 + 7
    width = n.bit_length()
    result = 0
    for i in range(1, n + 1):
        result = ((result << width) | i) % MOD
    return result
