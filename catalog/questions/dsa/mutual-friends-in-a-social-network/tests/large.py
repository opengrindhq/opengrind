N = 100_000


def random_network(rng):
    # Random friendships: about two friends each on average, so most answers are short.
    edges = set()
    while len(edges) < 100_000:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u != v:
            edges.add((min(u, v), max(u, v)))
    friends = [[] for _ in range(N)]
    for u, v in sorted(edges):
        friends[u].append(v)
        friends[v].append(u)
    for lst in friends:
        rng.shuffle(lst)
    a = rng.int(0, N - 1)
    b = rng.int(0, N - 1)
    while b == a:
        b = rng.int(0, N - 1)
    return {'friends': friends, 'a': a, 'b': b}


def hub_pair(rng):
    # Persons 0 and 1 both know persons 2 to 50,001: one shared list of 50,000.
    edges = set()
    for v in range(2, 50_002):
        edges.add((0, v))
        edges.add((1, v))
    friends = [[] for _ in range(N)]
    for u, v in sorted(edges):
        friends[u].append(v)
        friends[v].append(u)
    for lst in friends:
        rng.shuffle(lst)
    return {'friends': friends, 'a': 0, 'b': 1}


def disjoint_pair(rng):
    # Persons 0 and 1 have long friend lists that never overlap; the ids reach 99,999.
    edges = set()
    for v in range(2, 50_000):
        edges.add((0, v))
    for v in range(50_000, N):
        edges.add((1, v))
    friends = [[] for _ in range(N)]
    for u, v in sorted(edges):
        friends[u].append(v)
        friends[v].append(u)
    for lst in friends:
        rng.shuffle(lst)
    return {'friends': friends, 'a': 0, 'b': 1}
