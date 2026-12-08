MOD = 12345


def inverse(x):
    # Fermat's little theorem, which only holds when the modulus is prime.
    return pow(x, MOD - 2, MOD)


def construct_product_matrix(grid):
    total = 1
    for row in grid:
        for v in row:
            total = total * v % MOD
    return [[total * inverse(v) % MOD for v in row] for row in grid]
