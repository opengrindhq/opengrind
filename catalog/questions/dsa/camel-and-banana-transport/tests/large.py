def big_random(rng):
    return {'bananas': rng.int(60000, 100000), 'capacity': rng.int(5000, 10000), 'distance': rng.int(1000, 5000)}


def full_load(rng):
    # Largest stock and load on a long road where some bananas still arrive.
    return {'bananas': 100000, 'capacity': 10000, 'distance': 15000}


def tight_trips(rng):
    # Small loads on a short road: many trips per km, but some bananas still arrive.
    return {'bananas': 100000, 'capacity': rng.int(3, 50), 'distance': rng.int(1, 5)}
