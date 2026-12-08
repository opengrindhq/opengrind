"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000


def random_cars(rng):
    # Random spots and speeds that climb with position. Now and then a car is only a little slower than the
    # one before it, so that one car catches it and the merged fleet is still too fast for the cars behind.
    positions = sorted(rng.sample(range(1, LIMIT + 1), N))
    cars = []
    for i, p in enumerate(positions):
        speed = 9 * i + 1
        if i > 0 and rng.int(1, 500) == 1:
            speed = max(1, 9 * (i - 1) + 1 - rng.int(1, 3))
        cars.append([p, speed])
    return {"cars": cars}


def rising_cars(rng):
    positions = sorted(rng.sample(range(1, LIMIT + 1), N))
    speeds = sorted(rng.sample(range(1, LIMIT + 1), N))
    return {"cars": [[p, s] for p, s in zip(positions, speeds)]}


def falling_cars(rng):
    return {"cars": [[10 * i + 1, LIMIT - 9 * i] for i in range(N)]}
