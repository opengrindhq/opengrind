N = 100_000


def random_burst(rng):
    max_calls = rng.int(1, 1000)
    window = rng.int(1, 1_000_000)
    times = [rng.int(0, 1_000_000) for _ in range(N)]
    times.sort()
    return {"calls": ["RateLimiter"] + ["allow"] * N, "inputs": [[max_calls, window]] + [[t] for t in times]}


def full_range(rng):
    # Calls spaced 10,000 apart up to 999,990,000 with a window of 10^9: nothing expires, so the limit of 50,000
    # is reached at call 50,000 and every later call is rejected.
    return {"calls": ["RateLimiter"] + ["allow"] * N, "inputs": [[50_000, 1_000_000_000]] + [[i * 10_000] for i in range(N)]}


def same_instant(rng):
    # Every call at the same second: the first 99,999 pass and the last one is rejected.
    return {"calls": ["RateLimiter"] + ["allow"] * N, "inputs": [[99_999, 1]] + [[1_000_000_000] for _ in range(N)]}
