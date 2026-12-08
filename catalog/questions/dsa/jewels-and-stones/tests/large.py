"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_stones(rng):
    # Unique jewel letters, and 50 stones drawn from all 52 letters.
    jewels = rng.sample(LETTERS, rng.int(1, 50))
    stones = "".join(LETTERS[rng.int(0, 51)] for _ in range(50))
    return {"jewels": "".join(jewels), "stones": stones}


def all_q(rng):
    # One jewel type, and 50 stones of that same type.
    return {"jewels": "q", "stones": "q" * 50}


def upper_jewels(rng):
    # Every capital letter is a jewel, but the stones are all lower case, so none count.
    stones = "".join(LOWER[rng.int(0, 25)] for _ in range(50))
    return {"jewels": UPPER, "stones": stones}
