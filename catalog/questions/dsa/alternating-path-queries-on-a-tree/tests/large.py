# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def big_random_tree(rng):
    n = 100000
    heights = [rng.int(0, 1000000000) for _ in range(n)]
    edges = []
    for i in range(1, n):
        edges.append(rng.int(0, i - 1))
        edges.append(i)
    queries = []
    for _ in range(30000):
        if rng.int(0, 2) == 0:
            queries.extend([1, rng.int(0, n - 1), rng.int(0, 1000000000)])
        else:
            queries.extend([2, rng.int(0, n - 1), rng.int(0, n - 1)])
    return {'heights': heights, 'edges': edges, 'queries': queries}


def big_zigzag_line(rng):
    # A straight road of cities whose heights alternate low and high, so paths are long and deep.
    n = 100000
    heights = []
    for i in range(n):
        if i % 2 == 0:
            heights.append(rng.int(0, 400000000))
        else:
            heights.append(rng.int(600000000, 1000000000))
    edges = []
    for i in range(1, n):
        edges.append(i - 1)
        edges.append(i)
    queries = []
    for _ in range(30000):
        if rng.int(0, 2) == 0:
            queries.extend([1, rng.int(0, n - 1), rng.int(0, 1000000000)])
        else:
            queries.extend([2, rng.int(0, n - 1), rng.int(0, n - 1)])
    return {'heights': heights, 'edges': edges, 'queries': queries}


def big_star(rng):
    # One central city joined to every other city.
    n = 100000
    heights = [rng.int(0, 1000000000) for _ in range(n)]
    edges = []
    for i in range(1, n):
        edges.append(0)
        edges.append(i)
    queries = []
    for _ in range(30000):
        if rng.int(0, 2) == 0:
            queries.extend([1, rng.int(0, n - 1), rng.int(0, 1000000000)])
        else:
            queries.extend([2, rng.int(1, n - 1), rng.int(1, n - 1)])
    return {'heights': heights, 'edges': edges, 'queries': queries}


def small_random(rng):
    n = rng.int(2, 8)
    heights = [rng.int(0, 5) for _ in range(n)]
    edges = []
    for i in range(1, n):
        edges.append(rng.int(0, i - 1))
        edges.append(i)
    queries = []
    for _ in range(rng.int(1, 4)):
        if rng.int(0, 2) == 0:
            queries.extend([1, rng.int(0, n - 1), rng.int(0, 5)])
        else:
            queries.extend([2, rng.int(0, n - 1), rng.int(0, n - 1)])
    return {'heights': heights, 'edges': edges, 'queries': queries}
