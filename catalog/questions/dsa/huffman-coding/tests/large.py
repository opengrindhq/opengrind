"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 800


def random_freqs(rng):
    return {"freqs": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def equal_freqs(rng):
    # Every symbol has the largest frequency: many ties and the largest possible total.
    return {"freqs": [1_000_000_000] * N}


def rising_freqs(rng):
    # Frequencies 1 to 800 in order.
    return {"freqs": [i + 1 for i in range(N)]}
