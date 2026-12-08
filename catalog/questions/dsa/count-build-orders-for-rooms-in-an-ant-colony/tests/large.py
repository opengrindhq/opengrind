"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def star_colony(rng):
    return {"prev_room": [-1] + [0] * (N - 1)}


def chain_colony(rng):
    return {"prev_room": [-1] + list(range(N - 1))}


def random_colony(rng):
    # The rooms form a random tree, but their numbers are shuffled, so a room can be joined to a bigger number.
    labels = list(range(1, N))
    rng.shuffle(labels)
    order = [0] + labels
    prev = [-1] * N
    for k in range(1, N):
        prev[order[k]] = order[rng.int(0, k - 1)]
    return {"prev_room": prev}
