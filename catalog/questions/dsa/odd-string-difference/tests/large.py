"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_steps(rng):
    # 100 words of length 20. Most climb by 1 each step; one word falls by 1 each step, at a random place.
    odd_at = rng.int(0, 99)
    words = []
    for i in range(100):
        if i == odd_at:
            words.append("".join(chr(ord("z") - j) for j in range(20)))
        else:
            start = rng.int(0, 5)
            words.append("".join(chr(ord("a") + start + j) for j in range(20)))
    return {"words": words}


def large_pairs(rng):
    # 100 words of length 2. Each normal word has a gap of 3; the odd word "az" has a gap of 25.
    odd_at = rng.int(0, 99)
    words = []
    for i in range(100):
        if i == odd_at:
            words.append("az")
        else:
            start = rng.int(0, 22)
            words.append(chr(ord("a") + start) + chr(ord("a") + start + 3))
    return {"words": words}
