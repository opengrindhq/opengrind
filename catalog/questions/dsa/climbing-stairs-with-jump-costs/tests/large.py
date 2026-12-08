# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_costs(rng):
    return {"stairs": N, "cost_one": rng.int(0, 10_000), "cost_two": rng.int(0, 10_000), "cost_three": rng.int(0, 10_000)}


def max_values(rng):
    # Every cost at the limit, so the answer is as large as it can get.
    return {"stairs": N, "cost_one": 10_000, "cost_two": 10_000, "cost_three": 10_000}


def cheap_long(rng):
    # One-step jumps are expensive, so the climb leans on long jumps with alternating short ones.
    return {"stairs": N - 1, "cost_one": rng.int(5_000, 10_000), "cost_two": rng.int(1, 50), "cost_three": rng.int(1, 50)}
