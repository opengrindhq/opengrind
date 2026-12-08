"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_digits(rng):
    first = str(rng.int(1, 9))
    rest = "".join(str(rng.int(0, 9)) for _ in range(N - 1))
    return {"digits": first + rest, "k": rng.int(1, 50_000)}


def random_short_period(rng):
    k = rng.int(2, 300)
    base = [str(rng.int(0, 9)) for _ in range(k)]
    base[0] = str(rng.int(1, 9))
    s = ("".join(base) * (N // k + 1))[:N]
    return {"digits": s, "k": k}


def nines_then_eight(rng):
    return {"digits": "9" * (N - 1) + "8", "k": 1}
