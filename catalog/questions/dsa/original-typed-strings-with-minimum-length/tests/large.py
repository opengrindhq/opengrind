"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_text(rng):
    # Letters chosen at random: about 480,000 short runs, so every text is long enough and the answer is a product.
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(500000)), "k": 2000}


def long_runs(rng):
    # 1,000 runs of two letters with long lengths: most of the short texts come from the middle lengths.
    parts = []
    for i in range(1000):
        letter = "a" if i % 2 == 0 else "b"
        parts.append(letter * rng.int(1, 500))
    return {"word": "".join(parts), "k": 2000}
