# Generators for the large tests. Each takes the harness rng and returns the arguments by name.
# The checker computes the expected outputs; inputs stay at the limits.


def large_random(rng):
    return {"values": [rng.int(-1000000000, 1000000000) for _ in range(100000)]}


def large_sequence(rng):
    # Ordered values: the tree is filled in exactly the order they arrive.
    return {"values": [i + 1 for i in range(100000)]}


def large_even(rng):
    # An even count, so the last parent has only a left child.
    return {"values": [rng.int(-10000, 10000) for _ in range(99998)]}
