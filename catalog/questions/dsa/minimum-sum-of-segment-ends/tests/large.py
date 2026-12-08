"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _cut_targets(rng, nums, m):
    # Targets taken from a random cut into m pieces, so the input has an answer.
    n = len(nums)
    cuts = set()
    while len(cuts) < m - 1:
        cuts.add(rng.int(1, n - 1))
    bounds = [0] + sorted(cuts) + [n]
    targets = []
    for k in range(m):
        acc = nums[bounds[k]]
        for x in nums[bounds[k] + 1:bounds[k + 1]]:
            acc &= x
        targets.append(acc)
    return targets


def random_cut(rng):
    nums = [rng.int(1, 99999) for _ in range(10000)]
    return {"nums": nums, "targets": _cut_targets(rng, nums, 10)}


def random_mid(rng):
    n = rng.int(200, 500)
    nums = [rng.int(1, 99999) for _ in range(n)]
    return {"nums": nums, "targets": _cut_targets(rng, nums, rng.int(2, 10))}


def all_top(rng):
    # Every number at the limit and every piece wants the same value: the largest answer.
    return {"nums": [99999] * 10000, "targets": [99999] * 10}


def no_cut_top(rng):
    # Every piece would AND to 99999, so a target of 1 can never be met.
    return {"nums": [99999] * 10000, "targets": [1] * 10}
