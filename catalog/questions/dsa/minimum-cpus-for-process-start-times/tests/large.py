N = 100_000


def random_starts(rng):
    return {"starts": [rng.int(0, 1_000_000_000) for _ in range(N)], "duration": 1_000_000}


def spaced_starts(rng):
    # Ready times are 10,000 apart and each process takes 20,000, so two CPUs are enough and no process waits.
    return {"starts": [i * 10_000 for i in range(N)], "duration": 20_000}


def same_starts(rng):
    # Every process is ready at the limit, so each needs its own CPU.
    return {"starts": [1_000_000_000] * N, "duration": 1_000_000_000}
