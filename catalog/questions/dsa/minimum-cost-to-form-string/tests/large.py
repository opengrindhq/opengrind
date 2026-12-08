# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_cover(rng):
    n = 2000
    target = ''
    for _ in range(n):
        target += 'abc'[rng.int(0, 2)]
    parts = []
    costs = []
    for _ in range(50):
        length = rng.int(1, 20)
        start = rng.int(0, n - length)
        parts.append(target[start:start + length])
        costs.append(rng.int(0, 10000))
    parts[0] = 'a'
    parts[1] = 'b'
    parts[2] = 'c'
    return {'parts': parts, 'costs': costs, 'target': target}


def impossible_row(rng):
    # Only a and b appear in the target, and only a appears in the parts, so every b stays uncovered.
    n = 2000
    target = ''
    for _ in range(n):
        target += 'ab'[rng.int(0, 1)]
    parts = []
    costs = []
    for _ in range(50):
        length = rng.int(1, 20)
        parts.append('a' * length)
        costs.append(rng.int(0, 10000))
    return {'parts': parts, 'costs': costs, 'target': target}


def max_costs(rng):
    # Every part is a run of a, and the costs sit near the limit, so the answer is large.
    parts = []
    costs = []
    for _ in range(49):
        parts.append('a' * rng.int(1, 20))
        costs.append(rng.int(9000, 10000))
    parts.append('a')
    costs.append(10000)
    return {'parts': parts, 'costs': costs, 'target': 'a' * 2000}
