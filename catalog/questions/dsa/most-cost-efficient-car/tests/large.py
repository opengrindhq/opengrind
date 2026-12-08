'''Generators for the large tests. Each takes the harness seeded rng and returns the arguments by name.'''


def random_limits(rng):
    petrol = [rng.int(1, 10_000_000), rng.int(0, 100_000), rng.int(1, 100), rng.int(1, 500), rng.int(0, 100_000)]
    diesel = [rng.int(1, 10_000_000), rng.int(0, 100_000), rng.int(1, 100), rng.int(1, 500), rng.int(0, 100_000)]
    return {'petrol': petrol, 'diesel': diesel}


def top_values(rng):
    # Both cars at every limit: the largest totals possible, and a tie.
    car = [10_000_000, 100_000, 100, 500, 100_000]
    return {'petrol': list(car), 'diesel': list(car)}


def near_tie(rng):
    # Same car with a nearby price and its own random kilometres per litre.
    petrol = [rng.int(1, 10_000_000), rng.int(0, 100_000), rng.int(1, 100), rng.int(1, 500), rng.int(0, 100_000)]
    diesel = list(petrol)
    diesel[0] = max(1, min(10_000_000, petrol[0] + rng.int(-1000, 1000)))
    diesel[2] = rng.int(1, 100)
    return {'petrol': petrol, 'diesel': diesel}
