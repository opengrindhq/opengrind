"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def _distinct(rng):
    # N distinct values from the full allowed range, drawn without building the range itself.
    seen = set()
    out = []
    while len(out) < N:
        v = rng.int(-10**9, 10**9)
        if v not in seen:
            seen.add(v)
            out.append(v)
    return out


def no_repeat_large(rng):
    # Every value distinct, and k at its largest: no pair can match.
    return {"nums": _distinct(rng), "k": 100_000}


def boundary_large(rng):
    # One value repeats exactly k positions later, in the middle of the array.
    k = 50_000
    nums = _distinct(rng)
    i = rng.int(0, N - 1 - k)
    nums[i + k] = nums[i]
    return {"nums": nums, "k": k}


def far_large(rng):
    # The only repeat is one position beyond k, at the far end of the array.
    nums = _distinct(rng)
    k = 99_998
    nums[N - 1] = nums[0]
    return {"nums": nums, "k": k}
