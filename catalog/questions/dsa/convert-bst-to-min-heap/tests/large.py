# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
# A complete tree is given as its values row by row, so there are no gaps.
N = 100_000


def _complete_bst(values):
    s = sorted(values)
    n = len(s)
    out = [0] * n
    pos = [0]

    def walk(i):
        if i < n:
            walk(2 * i + 1)
            out[i] = s[pos[0]]
            pos[0] += 1
            walk(2 * i + 2)

    walk(0)
    return out


def _distinct(rng, count, lo, hi):
    seen = set()
    vals = []
    while len(vals) < count:
        v = rng.int(lo, hi)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    return vals


def random_tree(rng):
    return {'root': _complete_bst(_distinct(rng, N, -1_000_000_000, 1_000_000_000))}


def dense_full(rng):
    # 2^16 - 1 nodes: a perfect tree of 16 full rows.
    return {'root': _complete_bst(_distinct(rng, 65535, -1_000_000_000, 1_000_000_000))}


def rising_full(rng):
    # Values climb in steps of 20,000, from -1,000,000,000 up to 999,980,000.
    return {'root': _complete_bst([i * 20_000 - 1_000_000_000 for i in range(N)])}
