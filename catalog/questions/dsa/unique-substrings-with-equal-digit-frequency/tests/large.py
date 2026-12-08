# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(200))}


def all_zeros(rng):
    return {"s": "0" * 200}


def repeat_pair(rng):
    return {"s": "12" * 100}
