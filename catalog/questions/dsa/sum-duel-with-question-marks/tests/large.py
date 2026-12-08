"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 100_000
HALF = LENGTH // 2


def _random_string(rng, length):
    # About one character in four is a question mark.
    return "".join("?" if rng.int(0, 3) == 0 else str(rng.int(0, 9)) for _ in range(length))


def _half(rng, digits, marks, size):
    # One half: `marks` question marks at random places, the digits in the other places in random order.
    rng.shuffle(digits)
    chosen = set(rng.sample(range(size), marks))
    rest = iter(digits)
    return "".join("?" if i in chosen else str(next(rest)) for i in range(size))


def sum_random_mid(rng):
    # A few hundred characters, so the halves are unbalanced in every direction.
    return {"num": _random_string(rng, 2 * rng.int(50, 100))}


def sum_large_random(rng):
    # The longest string with random digits and question marks.
    return {"num": _random_string(rng, LENGTH)}


def sum_large_bob(rng):
    # Bob wins with unequal question marks: the right half has 2m more of them, and the fixed digits are chosen so
    # the left digit sum is exactly 9m more than the right one.
    left_marks = rng.int(0, 10_000)
    m = rng.int(1, 5_000)
    right_marks = left_marks + 2 * m
    right_digits = [rng.int(0, 9) for _ in range(HALF - right_marks)]
    target = sum(right_digits) + 9 * m
    left_digits = []
    remaining = target
    for _ in range(HALF - left_marks):
        d = min(9, remaining)
        left_digits.append(d)
        remaining -= d
    assert remaining == 0
    return {"num": _half(rng, left_digits, left_marks, HALF) + _half(rng, right_digits, right_marks, HALF)}


def sum_large_marks(rng):
    # Every character is a question mark, so the game is decided only by the count.
    return {"num": "?" * LENGTH}
