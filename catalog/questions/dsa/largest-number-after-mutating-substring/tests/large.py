"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    return {
        "num": "".join(str(rng.int(0, 9)) for _ in range(N)),
        "change": [rng.int(0, 9) for _ in range(10)],
    }


def all_ones(rng):
    # Every digit is 1 and the table lifts 1 to 9, so the whole string is one long run.
    return {"num": "1" * N, "change": [0, 9, 2, 3, 4, 5, 6, 7, 8, 9]}


def countdown(rng):
    # The digits fall from 9 to 0 over and over, and the table maps each digit to its mirror image.
    return {"num": "9876543210" * (N // 10), "change": [9, 8, 7, 6, 5, 4, 3, 2, 1, 0]}
