"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def _letters(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(N))


def random_text_k1(rng):
    # With k = 1 every letter qualifies, so the whole string is the answer.
    return {"s": _letters(rng), "k": 1}


def random_text_k3(rng):
    return {"s": _letters(rng), "k": 3}


def mostly_ab(rng):
    # A rare third letter cuts the text into many long stretches of a and b.
    s = "".join("c" if rng.int(0, 199) == 0 else "ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "k": 60}
