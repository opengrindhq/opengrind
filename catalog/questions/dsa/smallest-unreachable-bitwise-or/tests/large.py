"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def powers_present(rng):
    values = [1 << k for k in range(30)]
    values += [rng.int(3, 10**9) for _ in range(N - len(values))]
    rng.shuffle(values)
    return {"nums": values}


def small_powers_repeated(rng):
    return {"nums": [1 << rng.int(0, 2) for _ in range(N)]}
