"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence by name.
Expected outputs are computed by the build, never written here."""


def spread_out(rng):
    # Hits and queries spaced out over the whole range of timestamps.
    calls = ["HitCounter"]
    inputs = [[]]
    t = 1
    for _ in range(299):
        t += rng.int(1, 6000000)
        calls.append("hit" if rng.int(0, 1) == 0 else "get_hits")
        inputs.append([t])
    return {"calls": calls, "inputs": inputs}


def burst(rng):
    # Every call lands within a few seconds of the largest timestamps allowed.
    calls = ["HitCounter"]
    inputs = [[]]
    t = 1999999000
    for _ in range(299):
        t += rng.int(0, 1)
        calls.append("hit" if rng.int(0, 1) == 0 else "get_hits")
        inputs.append([t])
    return {"calls": calls, "inputs": inputs}
