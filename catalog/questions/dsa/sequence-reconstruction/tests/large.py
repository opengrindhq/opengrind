"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _perm(rng):
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return nums


def _chunks(nums, gap):
    # Runs of 11 values that overlap by one, so every neighbouring pair is stated once,
    # except the pair across position gap when gap is given.
    out = []
    start = 0
    while start < N - 1:
        end = min(start + 11, N)
        if gap is not None and start <= gap < end - 1:
            out.append(nums[start:gap + 1])
            out.append(nums[gap + 1:end])
        else:
            out.append(nums[start:end])
        start = end - 1
    return out


def _extras(rng, nums, count, longest, avoid):
    # Lists of positions in order, never using the position avoid.
    pool = [i for i in range(N) if i != avoid]
    out = []
    for _ in range(count):
        picks = sorted(rng.sample(pool, rng.int(2, longest)))
        out.append([nums[i] for i in picks])
    return out


def large_unique(rng):
    nums = _perm(rng)
    seqs = _chunks(nums, None) + _extras(rng, nums, 900, 90, None)
    rng.shuffle(seqs)
    return {"nums": nums, "sequences": seqs}


def large_one_gap(rng):
    nums = _perm(rng)
    gap = 6_543
    # The extras never touch the value after the gap, so nothing orders the two neighbours.
    seqs = _chunks(nums, gap) + _extras(rng, nums, 900, 90, gap + 1)
    rng.shuffle(seqs)
    return {"nums": nums, "sequences": seqs}


def large_random(rng):
    nums = _perm(rng)
    # At most 1,000 lists of at most 100 values: within the 10^5 total.
    seqs = _extras(rng, nums, 1_000, 100, None)
    rng.shuffle(seqs)
    return {"nums": nums, "sequences": seqs}
