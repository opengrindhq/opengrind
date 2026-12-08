N = 100_000


def random_schedule(rng):
    starts = [rng.int(0, 1_000_000) for _ in range(N)]
    durations = [rng.int(1, 10_000) for _ in range(N)]
    return {'starts': starts, 'durations': durations}


def shuffled_gaps(rng):
    # Starts are distinct, spaced 10 apart and shuffled, so the input is far out of arrival order and the sort matters.
    starts = [i * 10 for i in range(N)]
    rng.shuffle(starts)
    durations = [rng.int(1, 10_000) for _ in range(N)]
    return {'starts': starts, 'durations': durations}


def all_at_once(rng):
    # Every task arrives at time 0 with the longest duration, so the last finish time is 10^9, still within a 32-bit int.
    return {'starts': [0] * N, 'durations': [10_000] * N}
