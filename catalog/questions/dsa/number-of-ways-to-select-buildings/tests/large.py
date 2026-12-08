"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}


def alternating(rng):
    # Types alternate all the way, so most picks are good.
    return {"s": "01" * (N // 2)}


def one_zero(rng):
    # A single office with restaurants on both sides: every restaurant pair around it is a pick.
    return {"s": "1" * 50_000 + "0" + "1" * 49_999}


def few_zeros(rng):
    # Restaurants everywhere except three offices at random places.
    s = ["1"] * N
    for p in rng.sample(range(N), 3):
        s[p] = "0"
    return {"s": "".join(s)}
