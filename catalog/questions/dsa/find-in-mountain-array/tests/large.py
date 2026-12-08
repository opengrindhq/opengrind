"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _mountain(rng):
    # Distinct values. The highest one is the peak; the rest split into a rising side and a falling side.
    values = set()
    while len(values) < N:
        values.add(rng.int(0, 1_000_000_000))
    ordered = sorted(values)
    left, right = [ordered[0]], [ordered[1]]
    for v in ordered[2:-1]:
        if rng.int(0, 1):
            left.append(v)
        else:
            right.append(v)
    return left + [ordered[-1]] + right[::-1]


def target_on_rise(rng):
    arr = _mountain(rng)
    peak = arr.index(max(arr))
    return {"target": arr[rng.int(0, peak - 1)], "mountain_arr": arr}


def target_on_fall(rng):
    arr = _mountain(rng)
    peak = arr.index(max(arr))
    return {"target": arr[rng.int(peak + 1, len(arr) - 1)], "mountain_arr": arr}


def target_missing(rng):
    arr = _mountain(rng)
    present = set(arr)
    target = rng.int(0, 1_000_000_000)
    while target in present:
        target = rng.int(0, 1_000_000_000)
    return {"target": target, "mountain_arr": arr}
