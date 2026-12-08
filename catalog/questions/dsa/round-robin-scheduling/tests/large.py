"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000


def large_random(rng):
    arrival = [rng.int(0, 1_000_000) for _ in range(N)]
    burst = [rng.int(1, 1000) for _ in range(N)]
    quantum = rng.int(1, 1000)
    return {"arrival": arrival, "burst": burst, "quantum": quantum}


def large_quantum_one(rng):
    # Quantum 1 makes the most slices: about half a million.
    arrival = [rng.int(0, 5_000) for _ in range(N)]
    burst = [rng.int(1, 1000) for _ in range(N)]
    return {"arrival": arrival, "burst": burst, "quantum": 1}


def large_same_arrival(rng):
    # Every process arrives at time 0, so only the lower-number tie rule and the rotation decide the order.
    burst = [rng.int(1, 1000) for _ in range(N)]
    return {"arrival": [0] * N, "burst": burst, "quantum": 7}
