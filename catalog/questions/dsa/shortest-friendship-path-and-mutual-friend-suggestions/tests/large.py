N = 100_000


def random_friends(rng):
    # Random friendships, about 1.5 per user on average, with random source and target.
    edges = set()
    while len(edges) < 150_000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a != b:
            edges.add((min(a, b), max(a, b)))
    graph = [[] for _ in range(N)]
    for a, b in sorted(edges):
        graph[a].append(b)
        graph[b].append(a)
    for friends in graph:
        rng.shuffle(friends)
    return {'graph': graph, 'source': rng.int(0, N - 1), 'target': rng.int(0, N - 1)}


def hub_star(rng):
    # User 0 is friends with everyone, plus random extra friendships among the others.
    edges = set()
    for i in range(1, N):
        edges.add((0, i))
    while len(edges) < N + 40_000:
        a = rng.int(1, N - 1)
        b = rng.int(1, N - 1)
        if a != b:
            edges.add((min(a, b), max(a, b)))
    graph = [[] for _ in range(N)]
    for a, b in sorted(edges):
        graph[a].append(b)
        graph[b].append(a)
    for friends in graph:
        rng.shuffle(friends)
    return {'graph': graph, 'source': rng.int(1, N - 1), 'target': rng.int(1, N - 1)}


def long_chain(rng):
    # One long chain of 100,000 users with shuffled labels; the chain runs end to end.
    order = list(range(N))
    rng.shuffle(order)
    graph = [[] for _ in range(N)]
    for i in range(N - 1):
        a = order[i]
        b = order[i + 1]
        graph[a].append(b)
        graph[b].append(a)
    for friends in graph:
        rng.shuffle(friends)
    return {'graph': graph, 'source': order[0], 'target': order[-1]}
