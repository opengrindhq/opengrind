"""Generators for the large tests, at the constraint limit of 1,000 nodes. Each takes the harness's seeded `rng`
and returns the arguments by name. The expected answers are computed by the build, never written here."""

N = 1000


def big_random(rng):
    return {"head": [rng.int(-1000, 1000) for _ in range(N)]}


def big_blocks(rng):
    # Stretches of four values that cancel out, mixed with single kept values, so many runs can be removed.
    vals = []
    while len(vals) < N:
        if rng.int(0, 2) == 0:
            vals.append(rng.int(-1000, 1000))
        else:
            a, b, c = rng.int(-300, 300), rng.int(-300, 300), rng.int(-300, 300)
            vals += [a, b, c, -(a + b + c)]
    return {"head": vals[:N]}


def big_zeros(rng):
    return {"head": [0] * N}


def big_alternating(rng):
    # 999 nodes that swing between the two limits, so neighbours cancel and the answer is a long chain of leftovers.
    return {"head": [1000 if i % 2 == 0 else -1000 for i in range(N - 1)]}
