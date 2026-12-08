"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_window(rng):
    # The memory length is random, and the sharing delay is random within it.
    forget = rng.int(2, 1000)
    delay = rng.int(1, forget - 1)
    return {"n": 1000, "delay": delay, "forget": forget}


def long_memory(rng):
    # People keep the secret for most of the run, so the crowd grows large.
    return {"n": 1000, "delay": rng.int(1, 50), "forget": rng.int(900, 1000)}


def short_memory(rng):
    # People forget quickly, so only a small window of people is ever sharing.
    return {"n": 1000, "delay": rng.int(1, 5), "forget": rng.int(6, 60)}
