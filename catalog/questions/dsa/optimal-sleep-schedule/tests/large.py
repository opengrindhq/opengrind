# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

def random_schedule(rng):
    return {'hours': 1000, 'low': rng.int(0, 400), 'high': rng.int(600, 999), 'sleeps': [rng.int(1, 1000) for _ in range(200)]}


def max_cycle(rng):
    # Every night sleeps a full cycle of 1000 hours, the largest allowed value.
    return {'hours': 1000, 'low': 0, 'high': 999, 'sleeps': [1000] * 200}


def narrow_window(rng):
    low = rng.int(0, 900)
    return {'hours': 1000, 'low': low, 'high': low + rng.int(0, 20), 'sleeps': [rng.int(990, 1000) for _ in range(200)]}
