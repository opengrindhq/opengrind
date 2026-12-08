N = 100_000


def random_string(rng):
    return {'s': ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def all_z(rng):
    return {'s': 'z' * N}


def cycle_down(rng):
    # Letters z, y, ..., a repeated, so no run is sorted.
    return {'s': ''.join(chr(122 - i % 26) for i in range(N))}
