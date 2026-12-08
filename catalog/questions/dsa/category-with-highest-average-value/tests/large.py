"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pairs(rng):
    cats = []
    vals = []
    for _ in range(N):
        length = rng.int(1, 2)
        cats.append("".join(chr(97 + rng.int(0, 25)) for _ in range(length)))
        vals.append(rng.int(-10_000, 10_000))
    return {"categories": cats, "values": vals}


def many_categories(rng):
    cats = []
    vals = []
    for _ in range(N):
        cats.append("".join(chr(97 + rng.int(0, 25)) for _ in range(5)))
        vals.append(rng.int(-10_000, 10_000))
    return {"categories": cats, "values": vals}


def rising_row(rng):
    # Values climb from the lowest to the highest limit; categories cycle through the alphabet.
    cats = [chr(97 + i % 26) for i in range(N)]
    vals = [-10_000 + i * 20_000 // (N - 1) for i in range(N)]
    return {"categories": cats, "values": vals}


def full_row(rng):
    # Every value at the limit, so the answer is the largest possible; two categories tie.
    cats = ["alpha" if i % 2 == 0 else "beta" for i in range(N)]
    vals = [10_000] * N
    return {"categories": cats, "values": vals}
