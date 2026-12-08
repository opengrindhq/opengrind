def get_max_grid_happiness(m, n, introverts_count, extroverts_count):
    I, E = introverts_count, extroverts_count
    NONE = -1
    width = 3 ** (n - 1)
    states = 3 ** n
    best = [[[NONE] * (E + 1) for _ in range(I + 1)] for _ in range(states)]
    best[0][0][0] = 0
    for pos in range(m * n):
        col = pos % n
        nxt = [[[NONE] * (E + 1) for _ in range(I + 1)] for _ in range(states)]
        for s in range(states):
            up = s // width
            left = s % 3 if col > 0 else 0
            shifted = (s % width) * 3
            for u in range(I + 1):
                for v in range(E + 1):
                    cur = best[s][u][v]
                    if cur == NONE:
                        continue
                    if cur > nxt[shifted][u][v]:
                        nxt[shifted][u][v] = cur
                    if u < I:
                        gain = placed_gain(1, up, left)
                        if cur + gain > nxt[shifted + 1][u + 1][v]:
                            nxt[shifted + 1][u + 1][v] = cur + gain
                    if v < E:
                        gain = placed_gain(2, up, left)
                        if cur + gain > nxt[shifted + 2][u][v + 1]:
                            nxt[shifted + 2][u][v + 1] = cur + gain
        best = nxt
    return max(value for grid in best for row in grid for value in row)


def placed_gain(kind, up, left):
    total = 120 if kind == 1 else 40
    for q in (up, left):
        if q:
            total += -30 if kind == 1 else 20
            total += -30 if q == 1 else 20
    return total
