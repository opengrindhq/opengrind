# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Values are built to be distinct, so no test repeats a value.

def random_block(rng):
    n = 100_000
    vals = [i * 10_000 + rng.int(0, 9_999) + 1 for i in range(n)]
    rng.shuffle(vals)
    b = rng.int(1, n - 1)
    return {"complexities": vals, "a": n - b, "b": b}


def wide_gap(rng):
    n = 100_000
    vals = [i + 1 for i in range(n - 1)] + [1_000_000_000]
    rng.shuffle(vals)
    return {"complexities": vals, "a": 1, "b": n - 1}


def one_for_friend(rng):
    n = 100_000
    vals = [i * 10_000 + rng.int(0, 9_999) + 1 for i in range(n)]
    rng.shuffle(vals)
    return {"complexities": vals, "a": n - 1, "b": 1}
