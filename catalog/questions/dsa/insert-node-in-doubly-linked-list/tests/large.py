# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 10000


def random_list(rng):
    head = [rng.int(1, 99999) for _ in range(N)]
    head[0] = 100000
    return {"head": head, "k": rng.int(0, N), "val": rng.int(99990, 100000)}


def max_front(rng):
    head = [rng.int(1, 99999) for _ in range(N)]
    head[0] = 100000
    return {"head": head, "k": 0, "val": rng.int(99990, 100000)}


def max_end(rng):
    head = [rng.int(1, 99999) for _ in range(N)]
    head[0] = 100000
    return {"head": head, "k": N, "val": rng.int(99990, 100000)}
