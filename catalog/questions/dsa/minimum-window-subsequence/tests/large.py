"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000
LETTERS = "abcd"


def _text(rng, length):
    return "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(length))


def random_text(rng):
    return {"s1": _text(rng, N), "s2": _text(rng, 5)}


def tiled(rng):
    # The answer is the first 100 letters, since s2 repeats the same pattern.
    return {"s1": "ab" * 10_000, "s2": "ab" * 50}


def no_answer(rng):
    # s2 needs a b that s1 never has, so the scan from every start runs to the end.
    return {"s1": "a" * N, "s2": "a" * 99 + "b"}
