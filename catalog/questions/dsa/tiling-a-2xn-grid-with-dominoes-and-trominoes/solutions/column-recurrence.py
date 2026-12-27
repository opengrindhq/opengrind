def count_tilings(n: int) -> int:
    MOD = 10**9 + 7
    # f[w] is how many tilings a strip w columns wide has. An empty strip has one: no pieces.
    f = [1]
    for width in range(1, n + 1):
        # Sort the tilings by how they start. A start wider than the strip adds none.
        domino = f[width - 1]
        square = f[width - 2] if width >= 2 else 0
        l_pair = 2 * f[width - 3] if width >= 3 else 0  # two locked L-trominoes, either way up
        total = (domino + square + l_pair) % MOD
        f.append(total)
    return f[n]
