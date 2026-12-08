"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"nums": [rng.int(0, 1) for _ in range(N)]}


def sparse_ones(rng):
    # A 1 at every 317th place, so the gaps are long and the answer is a large product.
    return {"nums": [1 if i % 317 == 0 else 0 for i in range(N)]}


def five_ones_apart(rng):
    # Five 1s, each 1,000 places after the last. The product of the four gaps is 10^12.
    nums = []
    for _ in range(5):
        nums += [0] * 999 + [1]
    return {"nums": nums}
