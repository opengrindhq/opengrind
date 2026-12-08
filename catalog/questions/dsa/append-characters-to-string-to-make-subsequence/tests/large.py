"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _letters(rng, n, alphabet=26):
    return "".join(chr(97 + rng.int(0, alphabet - 1)) for _ in range(n))


def random_small(rng):
    return {"s": _letters(rng, rng.int(1, 12), 3), "t": _letters(rng, rng.int(1, 12), 3)}


def long_run(rng):
    return {"s": "a" * 100_000, "t": "a" * 99_999 + "b"}


def random_large(rng):
    return {"s": _letters(rng, 100_000), "t": _letters(rng, 100_000)}


def subsequence_large(rng):
    # t keeps 40,000 letters of s in their original order, so it is already a subsequence.
    s = _letters(rng, 100_000)
    keep = sorted(rng.sample(range(100_000), 40_000))
    return {"s": s, "t": "".join(s[i] for i in keep)}
