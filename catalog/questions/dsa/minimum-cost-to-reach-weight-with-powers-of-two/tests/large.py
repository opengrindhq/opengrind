"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_costs(rng):
    # Thirty random costs and a random target up to the limit.
    return {'costs': [rng.int(0, 10000) for _ in range(30)], 'min_weight': rng.int(9000, 10000)}


def rising_costs(rng):
    # Costs fall from 10000 to 1300 as the weights grow, so the cheap heavy items matter.
    return {'costs': [10000 - i * 300 for i in range(30)], 'min_weight': 9999}


def full_max(rng):
    # Every cost at the limit and the target at the limit.
    return {'costs': [10000] * 30, 'min_weight': 10000}
