# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def fill_row(rng):
    return {'calls': ['PoolAllocator'] + ['my_malloc'] * 32, 'inputs': [[]] * 33}


def fill_and_overflow(rng):
    return {'calls': ['PoolAllocator'] + ['my_malloc'] * 33, 'inputs': [[]] * 34}


def fill_then_drain(rng):
    calls = ['PoolAllocator'] + ['my_malloc'] * 32 + ['my_free'] * 32 + ['my_malloc']
    inputs = [[]] + [[]] * 32 + [[row] for row in range(32)] + [[]]
    return {'calls': calls, 'inputs': inputs}


def alternate(rng):
    calls = ['PoolAllocator'] + ['my_malloc', 'my_free'] * 16
    inputs = [[]] + [[], [0]] * 16
    return {'calls': calls, 'inputs': inputs}


def random_ops(rng):
    calls = ['PoolAllocator']
    inputs = [[]]
    for _ in range(N):
        if rng.int(0, 2) == 0:
            calls.append('my_free')
            inputs.append([rng.int(0, 31)])
        else:
            calls.append('my_malloc')
            inputs.append([])
    return {'calls': calls, 'inputs': inputs}


def churn(rng):
    calls = ['PoolAllocator'] + ['my_malloc'] * 32
    inputs = [[]] * 33
    for _ in range(N - 32):
        if rng.int(0, 1) == 0:
            calls.append('my_free')
            inputs.append([rng.int(0, 31)])
        else:
            calls.append('my_malloc')
            inputs.append([])
    return {'calls': calls, 'inputs': inputs}
