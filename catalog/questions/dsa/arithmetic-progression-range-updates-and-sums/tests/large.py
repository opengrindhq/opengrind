# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.


def random_mix(rng):
    n = 100_000
    arr = [rng.int(0, 1_000_000) for _ in range(n)]
    calls = ['ProgressionArray']
    inputs = [[arr]]
    for _ in range(100_000):
        l = rng.int(1, n)
        r = rng.int(l, n)
        if rng.int(1, 2) == 1:
            calls.append('update')
            inputs.append([l, r, rng.int(0, 1_000_000)])
        else:
            calls.append('range_sum')
            inputs.append([l, r])
    return {'calls': calls, 'inputs': inputs}


def narrow_updates(rng):
    # Most updates touch only a few cells, while the sums still cover wide ranges.
    n = 100_000
    arr = [rng.int(0, 1_000_000) for _ in range(n)]
    calls = ['ProgressionArray']
    inputs = [[arr]]
    for _ in range(100_000):
        l = rng.int(1, n)
        if rng.int(1, 3) == 1:
            r = min(n, l + rng.int(0, 2))
            calls.append('update')
            inputs.append([l, r, rng.int(0, 1_000_000)])
        else:
            r = rng.int(l, n)
            calls.append('range_sum')
            inputs.append([l, r])
    return {'calls': calls, 'inputs': inputs}


def past_two_to_the_53(rng):
    # The answers fit in 2^53, but the sums kept on the way pass it, so plain doubles come out one off.
    n = 100_000
    calls = ['ProgressionArray'] + ['update'] * 99_999 + ['range_sum']
    inputs = [[[0] * n]] + [[50_000, n, 999_999]] * 99_999 + [[1, n]]
    return {'calls': calls, 'inputs': inputs}


def max_values(rng):
    # Every cell at the limit, and whole-row updates at the largest value.
    n = 100_000
    top = 1_000_000
    calls = ['ProgressionArray', 'update', 'range_sum', 'update', 'range_sum', 'range_sum']
    inputs = [[[top] * n], [1, n, top], [1, n], [1, n, top], [1, n], [n, n]]
    return {'calls': calls, 'inputs': inputs}
