"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def rise_row(rng):
    # Props lie on lines of slope 1 at distinct offsets, so parallel props never touch.
    props = []
    for i in range(N):
        c = -5000 + 10 * i
        lo, hi = max(0, 1 - c), min(10_000, 10_000 - c)
        x1 = rng.int(lo, hi)
        x2 = rng.int(lo, hi)
        while x2 == x1:
            x2 = rng.int(lo, hi)
        if x1 > x2:
            x1, x2 = x2, x1
        props.append([x1, x1 + c, x2, x2 + c])
    rng.shuffle(props)
    return {"start": rng.int(0, 10_000), "props": props}


def fall_row(rng):
    # Same idea with slope -1, so the lower end of each prop is the one on the right.
    props = []
    for i in range(N):
        c = 10 + 10 * i
        lo, hi = 0, min(10_000, c - 1)
        x1 = rng.int(lo, hi)
        x2 = rng.int(lo, hi)
        while x2 == x1:
            x2 = rng.int(lo, hi)
        if x1 > x2:
            x1, x2 = x2, x1
        props.append([x1, c - x1, x2, c - x2])
    rng.shuffle(props)
    return {"start": rng.int(0, 10_000), "props": props}
