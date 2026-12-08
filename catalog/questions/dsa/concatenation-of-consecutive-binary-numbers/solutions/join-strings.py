def concatenated_binary(n):
    MOD = 10**9 + 7
    pieces = [bin(i)[2:] for i in range(1, n + 1)]
    return int("".join(pieces), 2) % MOD
