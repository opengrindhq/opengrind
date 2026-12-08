"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100000


def random_bits(rng):
    # Each value is 0 or 1 by chance, so the two counts land near half each.
    return {"reader": [rng.int(0, 1) for _ in range(N)]}


def exact_tie(rng):
    # Exactly half ones and half zeros, shuffled.
    bits = [1] * (N // 2) + [0] * (N // 2)
    rng.shuffle(bits)
    return {"reader": bits}


def one_extra(rng):
    # One more one than zeros, shuffled.
    bits = [1] * (N // 2 + 1) + [0] * (N // 2 - 1)
    rng.shuffle(bits)
    return {"reader": bits}
