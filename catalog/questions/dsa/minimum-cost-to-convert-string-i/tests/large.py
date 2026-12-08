"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 10**6


def chain_overflow(rng):
    # One chain a -> b -> ... -> z, each change at the limit. Each position costs 25 changes of 10^6.
    original = [chr(97 + i) for i in range(25)]
    changed = [chr(98 + i) for i in range(25)]
    return {"source": "a" * N, "target": "z" * N, "original": original, "changed": changed, "cost": [LIMIT] * 25}


def random_dense(rng):
    original = [chr(97 + rng.int(0, 25)) for _ in range(2000)]
    changed = [chr(97 + rng.int(0, 25)) for _ in range(2000)]
    cost = [rng.int(1, LIMIT) for _ in range(2000)]
    source = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    target = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"source": source, "target": target, "original": original, "changed": changed, "cost": cost}


def unreachable_large(rng):
    # The letter z never appears in any change, so one position at the front can never become z.
    original = [chr(97 + rng.int(0, 24)) for _ in range(2000)]
    changed = [chr(97 + rng.int(0, 24)) for _ in range(2000)]
    cost = [rng.int(1, LIMIT) for _ in range(2000)]
    source = "".join(chr(97 + rng.int(0, 24)) for _ in range(N))
    target = "z" + "".join(chr(97 + rng.int(0, 24)) for _ in range(N - 1))
    return {"source": source, "target": target, "original": original, "changed": changed, "cost": cost}


def random_medium(rng):
    # Only ten letters are in play, so the same pairs of letters come up again and again.
    original = [chr(97 + rng.int(0, 9)) for _ in range(2000)]
    changed = [chr(97 + rng.int(0, 9)) for _ in range(2000)]
    cost = [rng.int(1, 1000) for _ in range(2000)]
    source = "".join(chr(97 + rng.int(0, 9)) for _ in range(N))
    target = "".join(chr(97 + rng.int(0, 9)) for _ in range(N))
    return {"source": source, "target": target, "original": original, "changed": changed, "cost": cost}
