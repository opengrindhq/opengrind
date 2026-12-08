# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def sparse_random(rng):
    similar = [[] for _ in range(N)]
    clicked = rng.int(0, N - 1)
    similar[clicked] = [rng.int(0, N - 1) for _ in range(rng.int(1, 20))]
    return {"similar": similar, "clicked": clicked, "k": rng.int(0, 30)}


def full_last_list(rng):
    # The clicked movie has the longest list allowed, and k asks for all of it.
    similar = [[] for _ in range(N)]
    similar[N - 1] = [rng.int(0, N - 1) for _ in range(N)]
    return {"similar": similar, "clicked": N - 1, "k": N}


def shuffled_head(rng):
    ids = list(range(N))
    rng.shuffle(ids)
    similar = [[] for _ in range(N)]
    similar[0] = ids[:60000]
    return {"similar": similar, "clicked": 0, "k": rng.int(1, 100000)}
