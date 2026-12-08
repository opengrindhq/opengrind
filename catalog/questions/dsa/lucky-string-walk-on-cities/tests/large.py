'''Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.'''

def letters(rng, count):
    return ''.join(chr(97 + rng.int(0, 25)) for _ in range(count))

def large_complete(rng):
    n = 50
    roads = [[a, b] for a in range(n) for b in range(a + 1, n)]
    codes = [letters(rng, 3) for _ in range(n)]
    return {'codes': codes, 'roads': roads, 'target': letters(rng, 1500)}

def large_path(rng):
    n = 50
    roads = [[i, i + 1] for i in range(n - 1)]
    codes = [letters(rng, 3) for _ in range(n)]
    return {'codes': codes, 'roads': roads, 'target': letters(rng, 1500)}

def large_sparse(rng):
    n = 50
    pairs = [[a, b] for a in range(n) for b in range(a + 1, n)]
    roads = rng.sample(pairs, 200)
    codes = [letters(rng, 3) for _ in range(n)]
    return {'codes': codes, 'roads': roads, 'target': letters(rng, 900)}
