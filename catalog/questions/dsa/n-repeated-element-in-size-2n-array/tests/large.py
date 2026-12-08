"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000
TOP = 10_000


def _pick(rng):
    # The repeated value, and N other distinct values that differ from it.
    repeated = rng.int(0, TOP)
    others = rng.sample([v for v in range(TOP + 1) if v != repeated], N)
    return repeated, others


def random_mix(rng):
    # The repeated value is shuffled in among the others.
    repeated, others = _pick(rng)
    nums = [repeated] * N + others
    rng.shuffle(nums)
    return {"nums": nums}


def even_spread(rng):
    # The repeated value takes every even position, so its copies are never more than two apart.
    repeated, others = _pick(rng)
    nums = [0] * (2 * N)
    for k in range(N):
        nums[2 * k] = repeated
        nums[2 * k + 1] = others[k]
    return {"nums": nums}


def block(rng):
    # The repeated value fills the whole first half.
    repeated, others = _pick(rng)
    return {"nums": [repeated] * N + others}
