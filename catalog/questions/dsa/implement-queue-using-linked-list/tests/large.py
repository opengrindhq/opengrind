N = 100_000


def mixed_queue(rng):
    calls = ['MyQueue']
    inputs = [[]]
    for _ in range(N - 1):
        if rng.int(0, 2) == 0:
            calls.append('pop')
            inputs.append([])
        else:
            calls.append('push')
            inputs.append([rng.int(0, 1_000_000_000)])
    calls.append('pop')
    inputs.append([])
    return {'calls': calls, 'inputs': inputs}


def push_then_drain(rng):
    calls = ['MyQueue']
    inputs = [[]]
    for _ in range(50_000):
        calls.append('push')
        inputs.append([rng.int(0, 1_000_000_000)])
    for _ in range(50_000):
        calls.append('pop')
        inputs.append([])
    return {'calls': calls, 'inputs': inputs}


def empty_pop_storm(rng):
    calls = ['MyQueue']
    inputs = [[]]
    for _ in range(33_333):
        calls.append('push')
        inputs.append([rng.int(0, 1_000_000_000)])
        calls.append('pop')
        inputs.append([])
        calls.append('pop')
        inputs.append([])
    return {'calls': calls, 'inputs': inputs}
