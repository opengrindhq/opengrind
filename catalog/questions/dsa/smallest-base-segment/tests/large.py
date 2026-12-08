"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_fit(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {"segment_size": 100000, "missing_data": "".join(letters)}


def random_tight(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {"segment_size": 60000, "missing_data": "".join(letters)}


def all_z(rng):
    # One slot must hold the whole run: the largest possible copy count.
    return {"segment_size": 1, "missing_data": "z" * N}
