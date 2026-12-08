"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10000


def _balanced(rng):
    # Distinct sorted values, placed so the tree is complete and every value sits where a search expects it.
    vals = [-100000]
    for _ in range(N - 1):
        vals.append(vals[-1] + rng.int(1, 19))
    tree = [None] * N
    where = [0] * N
    count = [0]

    def fill(pos):
        if pos >= N:
            return
        fill(2 * pos + 1)
        tree[pos] = vals[count[0]]
        where[count[0]] = pos
        count[0] += 1
        fill(2 * pos + 2)

    fill(0)
    return tree, where


def middle(rng):
    tree, where = _balanced(rng)
    return {"root": tree, "p": "root[%d]" % where[N // 2]}


def largest(rng):
    tree, where = _balanced(rng)
    return {"root": tree, "p": "root[%d]" % where[N - 1]}


def smallest(rng):
    tree, where = _balanced(rng)
    return {"root": tree, "p": "root[%d]" % where[0]}
