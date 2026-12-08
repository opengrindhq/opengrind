"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 10_000


def random_small(rng):
    head = list(range(40))
    rng.shuffle(head)
    return {"head": head, "nums": rng.sample(head, 15)}


def random_max(rng):
    head = list(range(N))
    rng.shuffle(head)
    return {"head": head, "nums": rng.sample(head, 5000)}


def identity_max(rng):
    return {"head": list(range(N)), "nums": list(range(N))}


def alternating_max(rng):
    head = list(range(N))
    rng.shuffle(head)
    return {"head": head, "nums": head[::2]}
