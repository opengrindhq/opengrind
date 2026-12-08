# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 50_000


def biotonic_row(rng):
    # Distinct random values; the largest is the peak and each other value goes to the rising or falling run.
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(-10**9, 10**9))
    vals = sorted(seen)
    top = vals[-1]
    left, right = [], []
    for v in vals[:-1]:
        if rng.int(0, 1) == 0:
            left.append(v)
        else:
            right.append(v)
    return {"values": left + [top] + right[::-1]}


def rising_row(rng):
    # Strictly rising from -10^9 with steps of 40,000.
    return {"values": [-10**9 + i * 40000 for i in range(N)]}


def falling_row(rng):
    # Strictly falling over the same values.
    return {"values": [-10**9 + i * 40000 for i in reversed(range(N))]}
