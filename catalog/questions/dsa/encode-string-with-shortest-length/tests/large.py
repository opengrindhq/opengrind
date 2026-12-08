# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_100(rng):
    return {"s": "".join([chr(97 + rng.int(0, 2)) for _ in range(100)])}


def periodic_100(rng):
    unit = "".join([chr(97 + rng.int(0, 25)) for _ in range(7)])
    return {"s": (unit * 15)[:100]}


def full_run(rng):
    return {"s": "a" * 100}


def random_short(rng):
    n = rng.int(5, 12)
    return {"s": "".join([chr(97 + rng.int(0, 2)) for _ in range(n)])}


def nested_run(rng):
    return {"s": ("a" * 10 + "b") * 4}
