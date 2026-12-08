# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def random_road(rng):
    road = ''.join('x' if rng.int(0, 2) else '.' for _ in range(N))
    return {'road': road, 'budget': rng.int(1, 60000)}


def full_road(rng):
    # Every position is a pothole: one run of 100,000, and the budget is at its limit.
    return {'road': 'x' * N, 'budget': 1000000000}


def alternating_road(rng):
    # Runs of length one, separated by single smooth stretches.
    return {'road': 'x.' * (N // 2), 'budget': rng.int(1, 150000)}
