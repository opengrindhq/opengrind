# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_mix(rng):
    n = 100_000
    stack = [rng.int(0, 2) for _ in range(n)]
    value = [-1 if rng.int(0, 3) == 0 else rng.int(0, 100_000) for _ in range(n)]
    return {"stack": stack, "value": value}


def push_heavy(rng):
    # The first 60,000 operations are pushes, then only pops, all on random stacks.
    n = 100_000
    pushes = 60_000
    stack = [rng.int(0, 2) for _ in range(n)]
    value = [rng.int(0, 100_000) for _ in range(pushes)] + [-1] * (n - pushes)
    return {"stack": stack, "value": value}


def one_stack(rng):
    # All operations on stack 1, with two pushes for every pop.
    n = 100_000
    stack = [1] * n
    value = [-1 if i % 3 == 2 else rng.int(0, 100_000) for i in range(n)]
    return {"stack": stack, "value": value}
