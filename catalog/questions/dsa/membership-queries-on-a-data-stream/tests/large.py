N = 100000


def random_stream(rng):
    calls = ['StreamSet']
    inputs = [[]]
    for _ in range(N - 1):
        calls.append('add' if rng.int(1, 100) <= 50 else 'contains')
        inputs.append([rng.int(0, 50000)])
    return {'calls': calls, 'inputs': inputs}


def rising_stream(rng):
    calls = ['StreamSet']
    inputs = [[]]
    half = (N - 1) // 2
    for i in range(half):
        calls.append('add')
        inputs.append([i])
    for i in range(N - 1 - half):
        calls.append('contains')
        inputs.append([half + i])
    return {'calls': calls, 'inputs': inputs}


def wide_stream(rng):
    calls = ['StreamSet']
    inputs = [[]]
    for i in range(N - 1):
        if i == 0:
            calls.append('add')
            inputs.append([-1000000000])
        elif i == 1:
            calls.append('add')
            inputs.append([1000000000])
        else:
            calls.append('add' if rng.int(1, 2) == 1 else 'contains')
            inputs.append([rng.int(-1000000000, 1000000000)])
    return {'calls': calls, 'inputs': inputs}
