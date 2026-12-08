N = 100_000


def random_name(rng):
    length = rng.int(1, 10)
    return ''.join(chr(97 + rng.int(0, 25)) for _ in range(length))


def random_log(rng):
    pool = [random_name(rng) for _ in range(300)]
    timestamps = sorted(rng.int(0, 1_000_000) for _ in range(N))
    services = [pool[rng.int(0, 299)] for _ in range(N)]
    latencies = [rng.int(0, 1_000_000) for _ in range(N)]
    return {'timestamps': timestamps, 'services': services, 'latencies': latencies, 'k': rng.int(1, 1000)}


def burst_log(rng):
    # Many entries share a few timestamps inside one hour, so ties and repeats are common.
    pool = [random_name(rng) for _ in range(50)]
    timestamps = sorted(rng.int(0, 3600) for _ in range(N))
    services = [pool[rng.int(0, 49)] for _ in range(N)]
    latencies = [rng.int(0, 1_000_000) for _ in range(N)]
    return {'timestamps': timestamps, 'services': services, 'latencies': latencies, 'k': 1000}


def full_range(rng):
    # Every latency at the limit and every entry in the window: the largest possible percentiles.
    pool = [random_name(rng) for _ in range(300)]
    services = [pool[rng.int(0, 299)] for _ in range(N)]
    return {'timestamps': [1_000_000_000] * N, 'services': services, 'latencies': [1_000_000] * N, 'k': 1000}


def ramp_hundred(rng):
    return {'timestamps': list(range(100)), 'services': ['solo'] * 100, 'latencies': list(range(100)), 'k': 1}


def floor_trap(rng):
    # beta's 99th percentile is 99 (rank 99 of 1..100), alpha's is 99 too, so alpha wins the tie by name.
    return {'timestamps': list(range(200)), 'services': ['beta'] * 100 + ['alpha'] * 100, 'latencies': list(range(1, 101)) + [99] * 100, 'k': 1}
