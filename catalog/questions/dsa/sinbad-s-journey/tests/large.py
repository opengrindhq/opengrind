N = 100_000


def random_journey(rng):
    energy = [rng.int(0, 10_000) for _ in range(N)]
    wind = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {'energy': energy, 'wind': wind, 'start_energy': rng.int(0, 10_000)}


# Every station holds the most energy and the wind always helps: the largest answer.
def full_gain(rng):
    return {'energy': [10_000] * N, 'wind': [1] * N, 'start_energy': 10_000}


# Every move faces the strongest headwind, so the first move already fails.
def wall_of_wind(rng):
    return {'energy': [0] * N, 'wind': [-10_000] * N, 'start_energy': 10_000}
