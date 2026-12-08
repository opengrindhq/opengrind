"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def equal_top(rng):
    return {"nums": [1_000_000] * N}


def rising_run(rng):
    return {"nums": [1 + i for i in range(N)]}


def runs_random(rng):
    # Pieces of two or three values, each a pair, an equal triple or a rising run, laid end to end.
    out = []
    while len(out) < N:
        left = N - len(out)
        size = rng.int(2, 3)
        if size > left:
            size = left
        if left - size == 1:
            size = 5 - size
        base = rng.int(1, 999_998)
        if size == 2:
            out += [base, base]
        elif rng.int(0, 1) == 0:
            out += [base, base, base]
        else:
            out += [base, base + 1, base + 2]
    return {"nums": out}


def ones_then_three(rng):
    return {"nums": [1] * (N - 1) + [3]}
