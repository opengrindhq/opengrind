def max_wheels(rng):
    return {"vehicles": 100000, "wheels": 400000}


def random_split(rng):
    vehicles = rng.int(50000, 100000)
    wheels = rng.int(2 * vehicles, 4 * vehicles)
    wheels -= wheels % 2
    return {"vehicles": vehicles, "wheels": wheels}
