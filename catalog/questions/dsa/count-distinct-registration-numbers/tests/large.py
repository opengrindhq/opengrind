# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected answers are computed by the build, never written here.


def random_case(rng):
    k = rng.int(1, 10)
    digits = rng.sample(list(range(10)), k)
    return {"districts": rng.int(1, 100), "letters": rng.int(1, 26), "digits": digits}


def max_limits(rng):
    # Every limit at once: 100 districts, 26 letters, all ten digits in a shuffled order.
    digits = list(range(10))
    rng.shuffle(digits)
    return {"districts": 100, "letters": 26, "digits": digits}
