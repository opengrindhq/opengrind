N = 100_000


def rotation_yes(rng):
    s = ''.join(chr(rng.int(97, 122)) for _ in range(N))
    k = rng.int(0, N - 1)
    t = (s + s)[k:k + 50_000]
    return {'s': s, 't': t}


def rotation_no(rng):
    return {'s': 'a' * N, 't': 'a' * (N - 1) + 'b'}


def long_trap(rng):
    return {'s': 'ab' * 49_999, 't': 'ba' * 50_000}
