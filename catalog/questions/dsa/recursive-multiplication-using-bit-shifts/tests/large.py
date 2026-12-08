"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_pair(rng):
    return {"m": rng.int(1, 100_000_000), "n": rng.int(1, 100_000_000)}


def near_limit(rng):
    # Both values close to the upper limit, so the running total passes the modulus many times.
    return {"m": 99_999_937, "n": 100_000_000 - rng.int(1, 1000)}


def bit_pattern(rng):
    # N is a long run of mostly set bits, so almost every step adds a copy of M.
    return {"m": 67_108_863, "n": 16_777_215 + rng.int(0, 1000)}
