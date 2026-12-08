# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000
LIMIT = 1_000_000_000


def random_spread(rng):
    intervals = []
    for _ in range(N):
        start = rng.int(0, LIMIT - 1)
        intervals.append([start, rng.int(start, LIMIT)])
    return {'intervals': intervals, 'k': rng.int(0, LIMIT)}


def dense_short(rng):
    # Many short intervals start close together, so one window can catch a long run of them.
    intervals = []
    for _ in range(N):
        start = rng.int(0, 5_000)
        intervals.append([start, start + rng.int(0, 6)])
    return {'intervals': intervals, 'k': rng.int(0, 20)}


def all_same(rng):
    # Every interval spans the whole range at the limits, so the answer is N.
    return {'intervals': [[0, LIMIT] for _ in range(N)], 'k': LIMIT}


def rising_ends(rng):
    # Each interval starts 9,000 after the previous one and lasts 9,000,000.
    intervals = [[i * 9_000, i * 9_000 + 9_000_000] for i in range(N)]
    return {'intervals': intervals, 'k': 27_000}


def random_small(rng):
    n = rng.int(5, 30)
    intervals = []
    for _ in range(n):
        start = rng.int(0, 50)
        intervals.append([start, rng.int(start, 50)])
    return {'intervals': intervals, 'k': rng.int(0, 10)}
