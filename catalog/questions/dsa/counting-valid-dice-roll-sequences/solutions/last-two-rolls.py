from math import gcd


def count_roll_sequences(n: int) -> int:
    MOD = 10**9 + 7
    if n == 1:
        return 6
    # pairs[x][y]: sequences whose last two rolls are x, then y
    pairs = [[0] * 7 for _ in range(7)]
    for x in range(1, 7):
        for y in range(1, 7):
            if x != y and gcd(x, y) == 1:
                pairs[x][y] = 1
    for _ in range(n - 2):
        # col[y]: sequences whose last roll is y, whatever came before it
        col = [sum(pairs[x][y] for x in range(1, 7)) % MOD for y in range(7)]
        nxt = [[0] * 7 for _ in range(7)]
        for y in range(1, 7):
            for w in range(1, 7):
                if w != y and gcd(y, w) == 1:
                    # the new roll w must differ from the roll two back, x, so leave out x = w
                    nxt[y][w] = (col[y] - pairs[w][y]) % MOD
        pairs = nxt
    return sum(sum(row) for row in pairs) % MOD
