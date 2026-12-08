"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def palindrome_list(rng):
    half = [rng.int(0, 9) for _ in range(N // 2)]
    return {"head": half + half[::-1]}


def almost_palindrome(rng):
    # A palindrome with one value changed on one side only, so one mirrored pair now differs.
    half = [rng.int(0, 9) for _ in range(N // 2)]
    values = half + half[::-1]
    k = rng.int(0, N // 2 - 1)
    values[k] = (values[k] + 1) % 10
    return {"head": values}


def repeating_digits(rng):
    # 0 to 9 repeating: the first and last values differ (0 and 9), so it is not a palindrome.
    return {"head": [i % 10 for i in range(N)]}
