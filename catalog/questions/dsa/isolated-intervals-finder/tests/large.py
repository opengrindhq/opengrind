# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected outputs are computed by the build, never written here.

N = 100_000


def random_row(rng):
    intervals = []
    for _ in range(N):
        start = rng.int(0, 999_000_000)
        intervals.append([start, start + rng.int(0, 1000)])
    return {'intervals': intervals}


def sparse_row(rng):
    # Each interval sits in its own 10,000-wide slot, so none overlap; the input is shuffled.
    intervals = []
    for i in range(N):
        start = i * 10_000 + rng.int(0, 500)
        intervals.append([start, start + rng.int(0, 5000)])
    rng.shuffle(intervals)
    return {'intervals': intervals}


def full_row(rng):
    # Every interval is the whole range, so all overlap and the answer is empty.
    return {'intervals': [[0, 1_000_000_000] for _ in range(N)]}
