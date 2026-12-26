MOD = 10**9 + 7


# A table holds four counts for a block of columns. In row 1, a horizontal pair took the left end column.
# In column 1, one took the right end column. Multiplying two tables joins their blocks.
def multiply(x, y):
    return [
        [(x[0][0] * y[0][0] + x[0][1] * y[1][0]) % MOD, (x[0][0] * y[0][1] + x[0][1] * y[1][1]) % MOD],
        [(x[1][0] * y[0][0] + x[1][1] * y[1][0]) % MOD, (x[1][0] * y[0][1] + x[1][1] * y[1][1]) % MOD],
    ]


def count_tilings(n):
    # The part joined so far. No columns yet: joining this to a block changes nothing.
    joined = [[1, 0], [0, 1]]
    # The next block, one column wide. It doubles in width on every pass.
    block = [[1, 1], [1, 0]]
    while n > 0:
        if n & 1:
            joined = multiply(joined, block)
        block = multiply(block, block)
        n >>= 1
    return joined[0][0]
