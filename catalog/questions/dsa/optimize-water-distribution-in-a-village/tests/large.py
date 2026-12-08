"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def _pipes(rng, n, count):
    pipes = []
    for _ in range(count):
        a = rng.int(1, n)
        b = rng.int(1, n - 1)
        if b >= a:
            b += 1
        pipes.append([a, b, rng.int(0, 100000)])
    return pipes


def random_houses(rng):
    n = 10000
    wells = [rng.int(0, 100000) for _ in range(n)]
    return {"wells": wells, "pipes": _pipes(rng, n, 10000)}


def chain_houses(rng):
    n = 10000
    wells = [100000] * n
    pipes = [[i, i + 1, rng.int(0, 100000)] for i in range(1, n)]
    return {"wells": wells, "pipes": pipes}


def free_wells(rng):
    n = 10000
    return {"wells": [0] * n, "pipes": _pipes(rng, n, 10000)}
