from math import gcd


def count_roll_sequences(n: int) -> int:
    MOD = 10**9 + 7
    if n == 1:
        return 6
    # allowed[x][y]: 1 when roll y may come right after roll x
    allowed = [[0] * 7 for _ in range(7)]
    for x in range(1, 7):
        allowed[x] = [int(y > 0 and x != y and gcd(x, y) == 1) for y in range(7)]
    # pairs[x][y]: sequences whose last two rolls are x, then y
    pairs = allowed
    for length in range(3, n + 1):
        # col[y]: sequences whose last roll is y, whatever came before it
        col = [sum(pairs[x][y] for x in range(1, 7)) % MOD for y in range(7)]
        nxt = [[0] * 7 for _ in range(7)]
        for y in range(1, 7):
            for w in range(1, 7):
                if allowed[y][w]:
                    # the new roll w must differ from the roll two back, x, so leave out x = w
                    nxt[y][w] = (col[y] - pairs[w][y]) % MOD
        pairs = nxt
    return sum(sum(row) for row in pairs) % MOD
