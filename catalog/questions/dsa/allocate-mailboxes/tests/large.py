"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_houses(rng):
    # One hundred houses scattered across the street, with a random number of mailboxes.
    return {"houses": rng.sample(range(1, 10_001), N), "k": rng.int(1, N)}


def run_down(rng):
    # The top hundred positions, listed from the far end, with one mailbox.
    return {"houses": [10_000 - i for i in range(N)], "k": 1}


def one_each(rng):
    # One mailbox per house, so every walk is zero.
    return {"houses": rng.sample(range(1, 10_001), N), "k": N}
