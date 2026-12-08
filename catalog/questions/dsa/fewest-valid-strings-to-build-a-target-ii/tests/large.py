"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sliced_target(rng):
    # Two words of 50,000 letters over a and b, and a target made of the first half of each: it can be built.
    first = "".join(chr(97 + rng.int(0, 1)) for _ in range(50000))
    second = "".join(chr(97 + rng.int(0, 1)) for _ in range(50000))
    return {"words": [first, second], "target": first[:25000] + second[:25000]}


def binary_mix(rng):
    # One hundred words of 1,000 letters over a and b, and a random target over the same two letters.
    words = ["".join(chr(97 + rng.int(0, 1)) for _ in range(1000)) for _ in range(100)]
    target = "".join(chr(97 + rng.int(0, 1)) for _ in range(50000))
    return {"words": words, "target": target}


def single_letter(rng):
    # Two words of 50,000 a's and a target of 50,000 a's: one piece builds it.
    return {"words": ["a" * 50000, "a" * 50000], "target": "a" * 50000}
