N = 100_000


def mixed_ops(rng):
    elements = [rng.int(-10_000, 10_000) for _ in range(N)]
    size = N
    operations = []
    for _ in range(N):
        c = rng.int(0, 2)
        if c == 0 or size == 0:
            operations.append('push ' + str(rng.int(-10_000, 10_000)))
            size += 1
        elif c == 1:
            operations.append('pop')
            size -= 1
        else:
            operations.append('peek')
    return {'elements': elements, 'operations': operations}


def drain_all(rng):
    elements = [rng.int(0, 10_000) for _ in range(N)]
    return {'elements': elements, 'operations': ['pop'] * N}


def push_pop_pairs(rng):
    operations = []
    for i in range(N // 2):
        operations.append('push ' + str(i % 10_001))
        operations.append('pop')
    return {'elements': [], 'operations': operations}
