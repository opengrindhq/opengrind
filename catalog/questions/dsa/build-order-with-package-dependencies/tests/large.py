N = 100_000


def big_cycle(rng):
    # Every package needs the next one, and the last needs the first: no order exists.
    deps = [[i, (i + 1) % N] for i in range(N)]
    return {'n': N, 'deps': deps, 'target': 0}


def deep_chain(rng):
    # A chain of 1,500 packages that the target needs; the rest is noise it never reaches.
    deps = [[i, i + 1] for i in range(1499)]
    for _ in range(N - 1499):
        deps.append([rng.int(1500, N - 1), rng.int(1500, N - 1)])
    return {'n': N, 'deps': deps, 'target': 0}


def noise_unreachable(rng):
    # Target 0 needs only package 1; the rest is random, mostly cycles the target never reaches.
    deps = [[0, 1]]
    for _ in range(N - 1):
        deps.append([rng.int(2, N - 1), rng.int(2, N - 1)])
    return {'n': N, 'deps': deps, 'target': 0}
