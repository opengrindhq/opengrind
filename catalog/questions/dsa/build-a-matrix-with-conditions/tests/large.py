"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

K = 400


def _consistent(rng, order, count):
    # Random pairs, each oriented the way a hidden order puts them, so a grid exists.
    position = {v: i for i, v in enumerate(order)}
    pairs = []
    while len(pairs) < count:
        a, b = rng.int(1, K), rng.int(1, K)
        if a == b:
            continue
        if position[a] > position[b]:
            a, b = b, a
        pairs.append([a, b])
    return pairs


def planted(rng):
    # A hidden row order and a hidden column order; every rule agrees with them, and the grid is 400 by 400.
    rows = list(range(1, K + 1))
    cols = list(range(1, K + 1))
    rng.shuffle(rows)
    rng.shuffle(cols)
    return {"k": K, "row_conditions": _consistent(rng, rows, 10000), "col_conditions": _consistent(rng, cols, 10000)}


def loop_at_end(rng):
    # A chain of 399 row rules that runs through every number, closed back on itself by the last rule: no grid exists.
    rows = list(range(1, K + 1))
    rng.shuffle(rows)
    chain = [[rows[i], rows[i + 1]] for i in range(K - 1)]
    extra = _consistent(rng, rows, 10000 - K)
    row_conditions = chain + extra + [[rows[K - 1], rows[0]]]
    cols = list(range(1, K + 1))
    rng.shuffle(cols)
    return {"k": K, "row_conditions": row_conditions, "col_conditions": _consistent(rng, cols, 10000)}


def deep_chains(rng):
    # Rows run 1 above 2 above ... above 400; columns run 400 left of 399 left of ... left of 1. Each rule is repeated
    # at random, so the chains are long and repeated.
    row_chain = [[i, i + 1] for i in range(1, K)]
    col_chain = [[i + 1, i] for i in range(1, K)]
    row_conditions = [row_chain[rng.int(0, K - 2)] for _ in range(10000)]
    col_conditions = [col_chain[rng.int(0, K - 2)] for _ in range(10000)]
    return {"k": K, "row_conditions": row_conditions, "col_conditions": col_conditions}
