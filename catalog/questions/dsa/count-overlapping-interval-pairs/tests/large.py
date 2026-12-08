# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000

def random_intervals(rng):
    starts = [rng.int(0, 999_000_000) for _ in range(N)]
    ends = [s + rng.int(0, 1000) for s in starts]
    return {'start': starts, 'end': ends}

def touching_chain(rng):
    # Each interval ends exactly where the next one starts, so only neighbours overlap.
    starts = [i * 10_000 for i in range(N)]
    ends = [s + 10_000 for s in starts]
    return {'start': starts, 'end': ends}

def all_identical(rng):
    # Every interval is the whole range, so the answer is about 5 billion, past 32 bits.
    return {'start': [0] * N, 'end': [1_000_000_000] * N}
