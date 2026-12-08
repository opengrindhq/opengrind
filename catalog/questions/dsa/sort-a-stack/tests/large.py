# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Stacks here hold 100 values, the limit, so the recursion goes as deep as it can.


def random_stack(rng):
    return {"stack": [rng.int(-1000000000, 1000000000) for _ in range(100)]}


def rising_stack(rng):
    # Values rise toward the top, so each insert has to walk past the whole stack.
    return {"stack": [i * 7 - 300 for i in range(100)]}


def equal_stack(rng):
    # Every value at the largest allowed size, all equal.
    return {"stack": [1000000000] * 100}
