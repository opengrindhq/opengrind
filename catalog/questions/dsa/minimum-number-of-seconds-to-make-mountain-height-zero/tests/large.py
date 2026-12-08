"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

HEIGHT = 100_000
CREW = 10_000


def random_crew(rng):
    return {"mountain_height": HEIGHT, "worker_times": [rng.int(1, 1_000_000) for _ in range(CREW)]}


def all_slowest(rng):
    # Every worker at the limit: the crew shares the mountain, and every worker has the same cost per metre.
    return {"mountain_height": HEIGHT, "worker_times": [1_000_000] * CREW}


def lone_slow_worker(rng):
    # One worker at the limit must clear everything: the answer is far above 32-bit range.
    return {"mountain_height": HEIGHT, "worker_times": [1_000_000]}
