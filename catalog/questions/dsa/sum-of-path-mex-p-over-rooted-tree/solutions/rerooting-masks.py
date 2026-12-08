PRIMES = [2, 3, 5, 7]


def _bit(x):
    m = 0
    for i, p in enumerate(PRIMES):
        if x % p == 0:
            m |= 1 << i
    return m


def _mex(mask):
    for i, p in enumerate(PRIMES):
        if not (mask >> i) & 1:
            return p
    return 11


def sum_path_mex_p(parent: list[int], values: list[int]) -> list[int]:
    n = len(values)
    children = [[] for _ in range(n)]
    root = 0
    for node, par in enumerate(parent):
        if par < 0:
            root = node
        else:
            children[par].append(node)
    bit = [_bit(x) for x in values]
    order = [root]
    for u in order:
        order.extend(children[u])
    # down[u][m]: nodes v in u's subtree whose path from u covers exactly the primes in mask m
    down = [[0] * 16 for _ in range(n)]
    for u in reversed(order):
        d = down[u]
        d[bit[u]] += 1
        for c in children[u]:
            for m in range(16):
                d[m | bit[u]] += down[c][m]
    # out[u][m]: nodes outside u's subtree whose path from u covers exactly mask m
    out = [[0] * 16 for _ in range(n)]
    for p in order:
        kids = children[p]
        total = [0] * 16
        for c in kids:
            for m in range(16):
                total[m] += down[c][m]
        for c in kids:
            oc = out[c]
            bc, bp = bit[c], bit[p]
            oc[bc | bp] += 1
            for m in range(16):
                oc[bc | m] += out[p][m]
                oc[bc | bp | m] += total[m] - down[c][m]
    res = []
    for u in range(n):
        s = 0
        for m in range(16):
            s += (down[u][m] + out[u][m]) * _mex(m)
        res.append(s)
    return res
