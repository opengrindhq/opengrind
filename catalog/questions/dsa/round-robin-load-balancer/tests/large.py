# Generators for the large tests. Each takes the harness's seeded rng and returns the calls and their inputs.

def mixed_ops(rng):
    present = ['srv' + str(i) for i in range(1000)]
    absent = []
    calls = ['RoundRobinLoadBalancer']
    inputs = [[list(present)]]
    for _ in range(100000):
        r = rng.int(0, 9)
        if r == 0 and len(present) > 1:
            name = present.pop(rng.int(0, len(present) - 1))
            absent.append(name)
            calls.append('remove')
            inputs.append([name])
        elif r == 1 and absent:
            name = absent.pop(rng.int(0, len(absent) - 1))
            present.append(name)
            calls.append('add')
            inputs.append([name])
        else:
            calls.append('next')
            inputs.append([])
    return {'calls': calls, 'inputs': inputs}


def only_next(rng):
    servers = ['srv' + str(i) for i in range(1000)]
    rng.shuffle(servers)
    calls = ['RoundRobinLoadBalancer'] + ['next'] * 100000
    inputs = [[servers]] + [[] for _ in range(100000)]
    return {'calls': calls, 'inputs': inputs}


def small_mixed(rng):
    present = ['a', 'b', 'c', 'd', 'e']
    absent = []
    calls = ['RoundRobinLoadBalancer']
    inputs = [[list(present)]]
    for _ in range(30):
        r = rng.int(0, 4)
        if r == 0 and len(present) > 1:
            name = present.pop(rng.int(0, len(present) - 1))
            absent.append(name)
            calls.append('remove')
            inputs.append([name])
        elif r == 1 and absent:
            name = absent.pop(rng.int(0, len(absent) - 1))
            present.append(name)
            calls.append('add')
            inputs.append([name])
        else:
            calls.append('next')
            inputs.append([])
    return {'calls': calls, 'inputs': inputs}
