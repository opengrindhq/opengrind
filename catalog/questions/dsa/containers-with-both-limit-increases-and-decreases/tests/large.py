# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_updates(rng):
    container = [rng.int(0, 999) for _ in range(N)]
    timestamp = list(range(N))
    rng.shuffle(timestamp)
    limit = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"container": container, "timestamp": timestamp, "limit": limit}


def zigzag_one_container(rng):
    # One container whose limit alternates between 0 and the maximum, with the updates shuffled.
    timestamp = list(range(N))
    rng.shuffle(timestamp)
    limit = [1_000_000_000 if t % 2 else 0 for t in timestamp]
    return {"container": [42] * N, "timestamp": timestamp, "limit": limit}


def all_distinct_containers(rng):
    # Every update is for its own container, so no container can both rise and fall.
    container = list(range(N))
    rng.shuffle(container)
    timestamp = [0] * N
    limit = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"container": container, "timestamp": timestamp, "limit": limit}
