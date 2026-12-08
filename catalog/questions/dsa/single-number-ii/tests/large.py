"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW = -2147483648
HIGH = 2147483647
TRIPLES = 9999  # 3 * 9999 + 1 = 29998 values, under the 30,000 limit


def _distinct(rng, count, lo, hi):
    seen = set()
    out = []
    while len(out) < count:
        v = rng.int(lo, hi)
        if v not in seen:
            seen.add(v)
            out.append(v)
    return out


def random_big(rng):
    values = _distinct(rng, TRIPLES + 1, LOW, HIGH)
    nums = []
    for v in values[:TRIPLES]:
        nums += [v, v, v]
    nums.append(values[TRIPLES])
    rng.shuffle(nums)
    return {"nums": nums}


def negative_big(rng):
    # Every triple is negative and the single value is the largest possible, so the sign bit matters.
    values = _distinct(rng, TRIPLES, LOW, -1)
    nums = []
    for v in values:
        nums += [v, v, v]
    nums.append(HIGH)
    rng.shuffle(nums)
    return {"nums": nums}


def ascending_big(rng):
    # Sorted input: the single value sits at the very end and is the largest in the list.
    values = sorted(_distinct(rng, TRIPLES + 1, -1_000_000_000, 1_000_000_000))
    nums = []
    for v in values[:TRIPLES]:
        nums += [v, v, v]
    nums.append(values[TRIPLES])
    return {"nums": nums}
