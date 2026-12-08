"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def full_range(rng):
    # Every value at the limit, and every query covers the whole array: exactly enough lowerings.
    return {"nums": [100_000 for _ in range(N)], "queries": [[0, N - 1] for _ in range(N)]}


def _random_ranges(rng, count):
    out = []
    for _ in range(count):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        out.append([min(a, b), max(a, b)])
    return out


def _cover_counts(queries):
    # How many queries cover each position, from a running sum of +1 and -1 marks.
    diff = [0] * (N + 1)
    for l, r in queries:
        diff[l] += 1
        diff[r + 1] -= 1
    counts = []
    total = 0
    for i in range(N):
        total += diff[i]
        counts.append(total)
    return counts


def tight(rng):
    # Each value is exactly the number of queries covering it, so the answer is true.
    queries = _random_ranges(rng, 50_000)
    return {"nums": _cover_counts(queries), "queries": queries}


def tight_false(rng):
    # The same kind of input, with one value raised by one: that position can no longer reach zero.
    queries = _random_ranges(rng, 50_000)
    nums = _cover_counts(queries)
    k = rng.int(0, N - 1)
    nums[k] += 1
    return {"nums": nums, "queries": queries}
