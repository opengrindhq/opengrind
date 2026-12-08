def check_record(n: int) -> int:
    # wrong: the same six counts, but the exact total is returned with no modulo
    ways = [[0, 0, 0], [0, 0, 0]]
    ways[0][0] = 1
    for _ in range(n):
        nxt = [[0, 0, 0], [0, 0, 0]]
        for a in range(2):
            for l in range(3):
                v = ways[a][l]
                nxt[a][0] += v
                if a == 0:
                    nxt[1][0] += v
                if l < 2:
                    nxt[a][l + 1] += v
        ways = nxt
    return sum(sum(row) for row in ways)
