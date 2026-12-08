# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 2000


def random_values(rng):
    return {"values": [rng.int(-1000000, 1000000) for _ in range(N)]}


def reversed_values(rng):
    # Strictly falling, so every new value goes to the very front.
    return {"values": [1000000 - i * 1000 for i in range(N)]}


def limit_values(rng):
    # Only the two extreme values, shuffled, so many equal values meet.
    vals = [-1000000 if i % 2 else 1000000 for i in range(N)]
    rng.shuffle(vals)
    return {"values": vals}
