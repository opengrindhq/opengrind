"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_short(rng):
    n = rng.int(20, 40)
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(n))}


def random_medium(rng):
    n = rng.int(300, 500)
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(n))}


def all_ones_max(rng):
    # The largest answer the statement allows: every substring counts, so the modulus must be applied.
    return {"s": "1" * N}


def random_max(rng):
    # Mostly 1s, so long runs dominate the count.
    return {"s": "".join("1" if rng.int(1, 10) > 1 else "0" for _ in range(N))}


def blocks_max(rng):
    # Runs of 1s of random length, each closed by a single 0, filling the limit.
    parts, total = [], 0
    while total < N:
        k = rng.int(1, 50)
        parts.append("1" * k)
        parts.append("0")
        total += k + 1
    return {"s": "".join(parts)[:N]}


def long_run_tail(rng):
    # One long run, a single 0, then a second long run that is shorter.
    return {"s": "1" * 60_000 + "0" + "1" * 39_999}
