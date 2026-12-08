"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 10**9
HALF = 500_000_000


def _pairs(rng, k):
    # Each pair is a value and a partner that makes its sum a multiple of k.
    reach = HALF // k
    arr = []
    for _ in range(N // 2):
        a = rng.int(-HALF, HALF)
        m = rng.int(-reach, reach)
        arr.append(a)
        arr.append(m * k - a)
    return arr


def solvable(rng):
    k = rng.int(2, 100_000)
    arr = _pairs(rng, k)
    rng.shuffle(arr)
    return {"arr": arr, "k": k}


def one_off(rng):
    # The sum of all values is no longer a multiple of k after this nudge, so no split can work.
    k = rng.int(2, 100_000)
    arr = _pairs(rng, k)
    rng.shuffle(arr)
    arr[0] = arr[0] + 1 if arr[0] < LIMIT else arr[0] - 1
    return {"arr": arr, "k": k}


def half_odd(rng):
    # 99,999 values leave k / 2 when divided by k, and one value is 0.
    arr = [50_000] * (N - 1) + [0]
    rng.shuffle(arr)
    return {"arr": arr, "k": 100_000}
