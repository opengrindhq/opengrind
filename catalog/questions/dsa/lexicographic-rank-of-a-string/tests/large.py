# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

ALPHA = list("abcdefghijklmnopqrstuvwxyz")


def random_twelve(rng):
    # Twelve distinct letters in random order.
    letters = list(ALPHA)
    rng.shuffle(letters)
    return {"s": "".join(letters[:12])}


def random_sample(rng):
    # Another random set of twelve distinct letters.
    return {"s": "".join(rng.sample(ALPHA, 12))}


def near_top(rng):
    # Twelve distinct letters sorted from the largest down, so the rank is close to the maximum.
    letters = rng.sample(ALPHA, 12)
    return {"s": "".join(sorted(letters, reverse=True))}
