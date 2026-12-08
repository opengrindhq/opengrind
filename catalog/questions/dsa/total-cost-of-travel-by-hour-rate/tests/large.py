# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_trip(rng):
    return dict(r1=rng.int(0, 10000), r2=rng.int(0, 10000), n=rng.int(1, 100000), x=rng.int(0, 1000000))


def long_trip(rng):
    # Long trips at the time limit, with a short first block so the second rate applies for most hours.
    return dict(r1=rng.int(1, 10000), r2=rng.int(1, 10000), n=rng.int(1, 1000), x=rng.int(900000, 1000000))


def max_trip(rng):
    # Largest trip time with a high second rate: the answer is near its maximum.
    return dict(r1=10000, r2=9999, n=10000, x=1000000)
