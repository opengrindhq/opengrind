# Large tests sit at the distance limit. Battery is 0, the top limit, or a random value in between.

def max_empty(rng):
    return {"distance": 60, "battery": 0}


def max_full(rng):
    return {"distance": 60, "battery": 1000}


def max_random(rng):
    return {"distance": 60, "battery": rng.int(1, 999)}
