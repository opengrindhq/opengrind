def concatenated_binary(n):
    MOD = 10**9 + 7
    pieces = []
    for i in range(1, n + 1):
        piece = bin(i)[2:]
        pieces.append(piece)
    joined = "".join(pieces)
    value = int(joined, 2)
    return value % MOD
