# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_queue(rng):
    return {"queue": "".join("-AB"[rng.int(0, 2)] for _ in range(N))}


def sparse_queue(rng):
    chars = ["-"] * N
    spots = rng.sample(list(range(N)), 300)
    for k, p in enumerate(spots):
        chars[p] = "A" if k % 2 == 0 else "B"
    return {"queue": "".join(chars)}


def split_queue(rng):
    # Every A on the left, every B on the right, so no voter sits between a reachable pair.
    return {"queue": "A" * 50_000 + "B" * 50_000}
