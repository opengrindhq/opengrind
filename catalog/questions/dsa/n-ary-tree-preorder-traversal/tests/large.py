"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A tree is a list of [value, [child positions]]; position 0 is the root."""


def random_tree(rng):
    # 10,000 nodes. Each node's parent is one of the 40 nodes before it, so the tree is deep but not a chain.
    n = 10000
    records = [[rng.int(0, 10000), []] for _ in range(n)]
    for i in range(1, n):
        parent = rng.int(max(0, i - 40), i - 1)
        records[parent][1].append(i)
    return {"root": records}


def chain(rng):
    # 1,001 nodes in one line: the height is 1,000, the most the statement allows.
    n = 1001
    records = [[rng.int(0, 10000), [i + 1]] for i in range(n - 1)]
    records.append([rng.int(0, 10000), []])
    return {"root": records}


def broom(rng):
    # One root with 9,999 leaf children: a single wide level.
    n = 10000
    records = [[rng.int(0, 10000), list(range(1, n))]]
    for _ in range(n - 1):
        records.append([rng.int(0, 10000), []])
    return {"root": records}
