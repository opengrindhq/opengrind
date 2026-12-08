"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def binary_random(rng):
    return {
        "s": "".join("ab"[rng.int(0, 1)] for _ in range(100)),
        "t": "".join("ab"[rng.int(0, 1)] for _ in range(100)),
    }


def letters_random(rng):
    return {
        "s": "".join(chr(97 + rng.int(0, 25)) for _ in range(100)),
        "t": "".join(chr(97 + rng.int(0, 25)) for _ in range(100)),
    }


def almost_all_a(rng):
    # Each piece of t that contains the final b differs from the matching piece of s in one position.
    return {"s": "a" * 100, "t": "a" * 99 + "b"}
