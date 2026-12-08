"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
HALF = N // 2


def queries_in(rng, n, count, max_span=None):
    # A query is [a, b, c, d]: a range in the first half, then a range in the second half.
    half = n // 2
    out = []
    for _ in range(count):
        a = rng.int(0, half - 1)
        b = rng.int(a, half - 1) if max_span is None else min(half - 1, a + rng.int(0, max_span))
        c = rng.int(half, n - 1)
        d = rng.int(c, n - 1) if max_span is None else min(n - 1, c + rng.int(0, max_span))
        out.append([a, b, c, d])
    return out


def random_small(rng):
    n = 12
    s = "".join("abc"[rng.int(0, 2)] for _ in range(n))
    return {"s": s, "queries": queries_in(rng, n, 8)}


def random_binary_small(rng):
    n = 10
    s = "".join("ab"[rng.int(0, 1)] for _ in range(n))
    return {"s": s, "queries": queries_in(rng, n, 6)}


def random_binary(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(N))
    return {"s": s, "queries": queries_in(rng, N, 50_000)}


def mirror_text(rng):
    # The second half is the first half reversed, so the whole string is a palindrome to start with.
    first = "".join("abc"[rng.int(0, 2)] for _ in range(HALF))
    return {"s": first + first[::-1], "queries": queries_in(rng, N, 50_000, max_span=2)}


def all_same(rng):
    return {"s": "z" * N, "queries": queries_in(rng, N, 50_000)}
