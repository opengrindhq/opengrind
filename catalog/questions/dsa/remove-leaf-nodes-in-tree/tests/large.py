"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 50_000


def random_tree(rng):
    out = [rng.int(1, 10_000)]
    created = 1
    i = 0
    while i < created:
        c = min(rng.int(0, 3), N - created)
        if c == 0 and created < N:
            c = 1
        out.append(c)
        for _ in range(c):
            out.append(rng.int(1, 10_000))
        created += c
        i += 1
    return {"tree": out}


def chain_tree(rng):
    vals = [rng.int(1, 10_000) for _ in range(N)]
    out = [vals[0]]
    for k in range(1, N):
        out.append(1)
        out.append(vals[k])
    out.append(0)
    return {"tree": out}


def wide_tree(rng):
    kids = [rng.int(1, 10_000) for _ in range(N - 1)]
    return {"tree": [rng.int(1, 10_000), N - 1] + kids + [0] * (N - 1)}
