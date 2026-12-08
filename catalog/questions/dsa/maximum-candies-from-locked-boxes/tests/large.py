"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _random_containment(rng):
    # Each box after the first sits inside an earlier box, so every box is inside at most one other.
    contained = [[] for _ in range(N)]
    for box in range(1, N):
        contained[rng.int(0, box - 1)].append(box)
    return contained


def random_tree(rng):
    contained = _random_containment(rng)
    status = [rng.int(0, 1) for _ in range(N)]
    candies = [rng.int(1, 1000) for _ in range(N)]
    keys = [rng.sample(list(range(N)), rng.int(0, 2)) for _ in range(N)]
    return {"status": status, "candies": candies, "keys": keys, "contained_boxes": contained, "initial_boxes": [0]}


def long_chain(rng):
    # Box i sits inside box i - 1 and its key sits there too, so every box is reached in order, one after another.
    contained = [[box + 1] if box < N - 1 else [] for box in range(N)]
    keys = [[box + 1] if box < N - 1 else [] for box in range(N)]
    status = [1] + [0] * (N - 1)
    candies = [rng.int(1, 1000) for _ in range(N)]
    return {"status": status, "candies": candies, "keys": keys, "contained_boxes": contained, "initial_boxes": [0]}


def all_open(rng):
    # Every box open and every candy at the limit, so the answer is the largest possible total.
    return {
        "status": [1] * N,
        "candies": [1000] * N,
        "keys": [[] for _ in range(N)],
        "contained_boxes": _random_containment(rng),
        "initial_boxes": [0],
    }
