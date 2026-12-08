"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def random_possible(rng):
    machines = [rng.int(0, 100_000) for _ in range(N - 1)]
    # The last machine is chosen so the total splits evenly; its value stays within the limit.
    last = (-sum(machines)) % N + N * rng.int(0, 9)
    return {"machines": machines + [last]}


def random_impossible(rng):
    machines = [rng.int(0, 100_000) for _ in range(N - 1)]
    # One dress too many or too few for an even split, so the answer is -1.
    last = (-sum(machines)) % N + 1 + N * rng.int(0, 9)
    return {"machines": machines + [last]}


def rising_machines(rng):
    return {"machines": [10 * i for i in range(N)]}
