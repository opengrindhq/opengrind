# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_stacks(rng):
    return dict(stack1=[rng.int(1, 10_000) for _ in range(N)], stack2=[rng.int(1, 10_000) for _ in range(N)], stack3=[rng.int(1, 10_000) for _ in range(N)])


def equal_stacks(rng):
    # Every item at the limit, so all three sums match at the largest possible value.
    return dict(stack1=[10_000] * N, stack2=[10_000] * N, stack3=[10_000] * N)


def skewed_stacks(rng):
    # One long stack of ones against two short stacks of tens, all summing to 100,000.
    return dict(stack1=[1] * N, stack2=[10_000] * 10, stack3=[10_000] * 10)


def random_small(rng):
    return dict(stack1=[rng.int(1, 9) for _ in range(rng.int(1, 8))], stack2=[rng.int(1, 9) for _ in range(rng.int(1, 8))], stack3=[rng.int(1, 9) for _ in range(rng.int(1, 8))])
