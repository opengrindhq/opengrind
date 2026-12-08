"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_region(rng):
    names = ['Region ' + str(i) for i in range(N)]
    caps = ['City ' + str(i) for i in range(N)]
    order = list(range(N))
    rng.shuffle(order)
    return {'states': [names[i] for i in order], 'capitals': [caps[i] for i in order], 'state': names[rng.int(0, N - 1)]}


def last_region(rng):
    names = ['Region ' + str(i) for i in range(N)]
    caps = ['City ' + str(i) for i in range(N)]
    return {'states': names, 'capitals': caps, 'state': names[-1]}
