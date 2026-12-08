N = 100_000


def random_both(rng):
    return {'src': [rng.int(0, 10_000) for _ in range(N)], 'dst': [rng.int(0, 10_000) for _ in range(N)]}


def max_full(rng):
    return {'src': [10_000] * N, 'dst': [10_000] * N}


def max_src_short(rng):
    return {'src': [10_000] * N, 'dst': [rng.int(0, 3) for _ in range(N)]}
