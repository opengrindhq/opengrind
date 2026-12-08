"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_text(rng):
    source = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    target = "".join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {"source": source, "target": target}


def one_letter_scarce(rng):
    # Only the last letter of source is an `a`, so every pass can match just one letter of target.
    return {"source": "b" * (N - 1) + "a", "target": "a" * N}


def two_letter_random(rng):
    source = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    target = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"source": source, "target": target}
