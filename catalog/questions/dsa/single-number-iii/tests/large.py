"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW, HIGH = -2_147_483_648, 2_147_483_647
PAIRS = 14_999  # 2 × 14,999 values twice, plus 2 singles: 30,000 numbers


def _pool(rng, k, lo, hi, taken):
    out = []
    while len(out) < k:
        v = rng.int(lo, hi)
        if v not in taken:
            taken.add(v)
            out.append(v)
    return out


def _numbers(rng, singles, lo, hi):
    taken = set(singles)
    pairs = _pool(rng, PAIRS, lo, hi, taken)
    nums = singles + pairs + pairs
    rng.shuffle(nums)
    return {"nums": nums}


def large_random(rng):
    singles = _pool(rng, 2, LOW, HIGH, set())
    return _numbers(rng, singles, LOW, HIGH)


def large_limits(rng):
    return _numbers(rng, [LOW, HIGH], LOW, HIGH)


def large_zero_pairs(rng):
    return _numbers(rng, [0, 77], -20_000, 20_000)
