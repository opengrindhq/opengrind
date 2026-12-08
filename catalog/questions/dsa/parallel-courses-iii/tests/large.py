"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
MAX_TIME = 10_000


def random_courses(rng):
    # Courses take a random order; every prerequisite points forward in it, so there is no cycle.
    order = list(range(1, N + 1))
    rng.shuffle(order)
    seen = set()
    relations = []
    while len(relations) < N:
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        pair = (order[i], order[j])
        if pair in seen:
            continue
        seen.add(pair)
        relations.append([pair[0], pair[1]])
    time = [rng.int(1, MAX_TIME) for _ in range(N)]
    return {"n": N, "relations": relations, "time": time}


def chain_backwards(rng):
    # One chain, listed from its last course back to its first, so a single pass sees each link too early.
    relations = [[i, i + 1] for i in range(N - 1, 0, -1)]
    time = [rng.int(1, MAX_TIME) for _ in range(N)]
    return {"n": N, "relations": relations, "time": time}


def full_chain(rng):
    # One chain at the largest time: every course takes 10,000 months, so the answer is the largest possible.
    relations = [[i, i + 1] for i in range(1, N)]
    return {"n": N, "relations": relations, "time": [MAX_TIME] * N}
