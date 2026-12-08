"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000


def _distinct_queries(rng, n, count):
    # Random [left, right] pairs with no pair repeated.
    seen = set()
    out = []
    while len(out) < count:
        left = rng.int(0, n - 1)
        right = rng.int(left, n - 1)
        if (left, right) not in seen:
            seen.add((left, right))
            out.append([left, right])
    return out


def random_bits(rng):
    s = "".join("01"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "k": rng.int(1, 50_000), "queries": _distinct_queries(rng, N, Q)}


def long_runs(rng):
    # Runs of one character, 1 to 2,000 long, alternating between 0 and 1.
    chars = []
    bit = 0
    while len(chars) < N:
        run = rng.int(1, 2_000)
        chars.extend("01"[bit] * run)
        bit ^= 1
    s = "".join(chars[:N])
    return {"s": s, "k": rng.int(1, 40), "queries": _distinct_queries(rng, N, Q)}


def all_zeros(rng):
    # Every substring has no ones, so every substring counts.
    return {"s": "0" * N, "k": rng.int(1, 5), "queries": _distinct_queries(rng, N, Q)}
