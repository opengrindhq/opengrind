"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _name(i):
    # Two-letter names, one for each index: unique for every i below 676.
    letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    return letters[i // 26] + letters[i % 26]


def long_chain(rng):
    # 101 cities in one line, 100 paths, listed in a random order.
    cities = [_name(i) for i in range(101)]
    paths = [[cities[i], cities[i + 1]] for i in range(100)]
    rng.shuffle(paths)
    return {"paths": paths}


def random_chain(rng):
    # A line of 101 cities picked at random from a larger pool, then the paths shuffled.
    pool = [_name(i) for i in range(120)]
    chain = rng.sample(pool, 101)
    paths = [[chain[i], chain[i + 1]] for i in range(100)]
    rng.shuffle(paths)
    return {"paths": paths}


def medium_chain(rng):
    # A line of 51 cities with random mixed-case names of one to ten letters.
    alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
    names = []
    while len(names) < 51:
        n = "".join(alphabet[rng.int(0, 51)] for _ in range(rng.int(1, 10)))
        if n not in names:
            names.append(n)
    paths = [[names[i], names[i + 1]] for i in range(50)]
    rng.shuffle(paths)
    return {"paths": paths}
