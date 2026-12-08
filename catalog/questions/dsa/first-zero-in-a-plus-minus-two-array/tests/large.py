# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def _walk(rng, length, start, allow_zero):
    # Steps of plus or minus 2 from start; zero is skipped unless allow_zero.
    if length <= 0:
        return []
    out = [start]
    for _ in range(length - 1):
        v = out[-1]
        options = [w for w in (v + 2, v - 2) if -10000 <= w <= 10000 and (allow_zero or w != 0)]
        out.append(options[rng.int(0, len(options) - 1)])
    return out


def _build(rng, n, p):
    # A row of length n whose first zero sits at index p.
    a = 2 if rng.int(0, 1) == 0 else -2
    prefix = _walk(rng, p, a, False)[::-1]
    b = 2 if rng.int(0, 1) == 0 else -2
    return prefix + [0] + _walk(rng, n - p - 1, b, True)


def far_zero_random(rng):
    # The first zero is the last element, after a long random walk.
    return {'values': _build(rng, N, N - 1)}


def big_values(rng):
    # Starts at the limit and falls to 0, then wanders on.
    left = list(range(10000, -1, -2))
    return {'values': left + _walk(rng, N - len(left), 2, True)}


def alternating_row(rng):
    # Values bounce between 4 and 2, so every jump is only 1 or 2 positions long; the zero is near the end.
    return {'values': [4, 2] * 49999 + [0, 2]}
