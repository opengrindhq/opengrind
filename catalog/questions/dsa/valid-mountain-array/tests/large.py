"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def big_mountain(rng):
    # Distinct values, the largest one at the peak; each other value goes to the left or the right slope.
    values = sorted(rng.sample(list(range(10_001)), N))
    peak = values.pop()
    rng.shuffle(values)
    left, right = [values[0]], [values[1]]
    for value in values[2:]:
        (left if rng.int(0, 1) == 0 else right).append(value)
    left.sort()
    right.sort(reverse=True)
    return {"arr": left + [peak] + right}


def big_plateau(rng):
    # The same shape, with one value repeated just before the peak: the rise is no longer strict.
    values = sorted(rng.sample(list(range(10_001)), N - 1))
    peak = values.pop()
    rng.shuffle(values)
    left, right = [values[0]], [values[1]]
    for value in values[2:]:
        (left if rng.int(0, 1) == 0 else right).append(value)
    left.sort()
    right.sort(reverse=True)
    arr = left + [peak] + right
    arr.insert(len(left), arr[len(left) - 1])
    return {"arr": arr}


def big_dip(rng):
    # A full mountain whose last two values are swapped, so the list ends on a rise.
    values = sorted(rng.sample(list(range(10_001)), N))
    peak = values.pop()
    rng.shuffle(values)
    left, right = [values[0]], [values[1]]
    for value in values[2:]:
        (left if rng.int(0, 1) == 0 else right).append(value)
    left.sort()
    right.sort(reverse=True)
    arr = left + [peak] + right
    arr[-1], arr[-2] = arr[-2], arr[-1]
    return {"arr": arr}
