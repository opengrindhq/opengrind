"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000
PATTERN = 9_000


def three_copies(rng):
    # The same pattern three times, with zeros in front of each copy. A valid cut always exists.
    pattern = [1] + [rng.int(0, 1) for _ in range(PATTERN - 1)]
    g0 = rng.int(0, 1_500)
    g1 = rng.int(0, 1_500)
    g2 = N - 3 * PATTERN - g0 - g1
    return {"arr": [0] * g0 + pattern + [0] * g1 + pattern + [0] * g2 + pattern}


def three_copies_swapped(rng):
    # The same copies, but one 1 and one 0 in the last copy trade places: the count of ones is unchanged.
    arr = three_copies(rng)["arr"]
    start = N - PATTERN
    ones = [k for k in range(start, N) if arr[k] == 1]
    zeros = [k for k in range(start, N) if arr[k] == 0]
    a = ones[rng.int(0, len(ones) - 1)]
    b = zeros[rng.int(0, len(zeros) - 1)]
    arr[a], arr[b] = 0, 1
    return {"arr": arr}


def random_bits(rng):
    return {"arr": [rng.int(0, 1) for _ in range(N)]}
