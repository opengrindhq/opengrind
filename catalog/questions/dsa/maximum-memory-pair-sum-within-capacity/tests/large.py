# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def large_random(rng):
    # Two random lists at the size limit, values anywhere in range, capacity at the top.
    downloads = [rng.int(1, 1000000000) for _ in range(N)]
    games = [rng.int(1, 1000000000) for _ in range(N)]
    return {'downloads': downloads, 'games': games, 'capacity': 1000000000}


def large_duplicates(rng):
    # Sizes from a small range, so many choices tie at the best total.
    downloads = [rng.int(1, 100) for _ in range(N)]
    games = [rng.int(1, 100) for _ in range(N)]
    return {'downloads': downloads, 'games': games, 'capacity': 100}


def large_full(rng):
    # Every item at the limit, so only lone items can be valid and they all tie.
    return {'downloads': [1000000000] * N, 'games': [1000000000] * N, 'capacity': 1000000000}
