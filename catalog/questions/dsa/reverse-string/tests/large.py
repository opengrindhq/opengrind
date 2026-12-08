"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def _printable(rng):
    # Printable ASCII runs from space (32) to tilde (126).
    return chr(32 + rng.int(0, 94))


def random_text(rng):
    return {"s": [_printable(rng) for _ in range(N)]}


def alternating(rng):
    return {"s": ["a", "b"] * (N // 2)}


def one_letter(rng):
    return {"s": ["x"] * N}


def ends_differ(rng):
    return {"s": ["a"] + ["b"] * (N - 2) + ["c"]}


def small_text(rng):
    n = rng.int(1, 40)
    return {"s": [_printable(rng) for _ in range(n)]}
