# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_digits(rng):
    return {"digits": "".join(str(rng.int(0, 9)) for _ in range(19))}


def lynx_long(rng):
    return {"digits": "4" + "".join(str(rng.int(0, 9)) for _ in range(18))}


def quill_edge(rng):
    return {"digits": "305" + "".join(str(rng.int(0, 9)) for _ in range(16))}
