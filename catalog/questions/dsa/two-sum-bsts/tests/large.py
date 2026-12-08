"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000
HALF = 5 * 10 ** 8  # values stay within half the limit, so a sum of two of them stays within the target's range


def _balanced(vals):
    # Sorted values laid out level by level as a balanced tree. A missing child is null, and nothing is listed under null.
    out, queue, head = [], [(0, len(vals))], 0
    while head < len(queue):
        lo, hi = queue[head]
        head += 1
        if lo >= hi:
            out.append(None)
            continue
        mid = (lo + hi) // 2
        out.append(vals[mid])
        queue.append((lo, mid))
        queue.append((mid + 1, hi))
    while out and out[-1] is None:
        out.pop()
    return out


def _chain(vals):
    # Ascending values in a chain that leans right.
    out = []
    for i, v in enumerate(vals):
        out.append(v)
        if i < len(vals) - 1:
            out.append(None)
    return out


def balanced_pair(rng):
    a = sorted(rng.sample(range(-HALF, HALF + 1), N))
    b = sorted(rng.sample(range(-HALF, HALF + 1), N))
    target = a[rng.int(0, N - 1)] + b[rng.int(0, N - 1)]
    return {"root1": _balanced(a), "root2": _balanced(b), "target": target}


def balanced_miss(rng):
    # Every value is even and the target is odd, so no pair can add up to it.
    a = sorted(rng.sample(range(-HALF, HALF + 1, 2), N))
    b = sorted(rng.sample(range(-HALF, HALF + 1, 2), N))
    target = 2 * rng.int(-HALF, HALF - 1) + 1
    return {"root1": _balanced(a), "root2": _balanced(b), "target": target}


def skewed_pair(rng):
    # Even values and an odd target: no pair can add up to it, so a search has to walk everything.
    a = sorted(rng.sample(range(-HALF, HALF + 1, 2), N))
    b = sorted(rng.sample(range(-HALF, HALF + 1, 2), N))
    target = 2 * rng.int(-HALF, HALF - 1) + 1
    return {"root1": _chain(a), "root2": _chain(b), "target": target}
