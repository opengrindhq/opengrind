import heapq

LIMIT = 2_000_000_000


def check(args, expected, actual):
    """A fill-in is valid when every edge is listed once, known weights are unchanged, every unknown
    weight is in range, and the shortest distance from source to destination is exactly target.
    An empty expected answer means no fill-in exists, so the only valid reply is an empty list."""
    if expected == []:
        return actual == []
    if not isinstance(actual, list) or actual == []:
        return False

    n = args["n"]
    edges = args["edges"]
    if len(actual) != len(edges):
        return False

    def key(a, b):
        return (min(a, b), max(a, b))

    given = {}
    for item in actual:
        if not isinstance(item, list) or len(item) != 3:
            return False
        a, b, w = item
        given[key(a, b)] = w
    if len(given) != len(edges):
        return False

    adj = [[] for _ in range(n)]
    for a, b, w in edges:
        if key(a, b) not in given:
            return False
        new_w = given[key(a, b)]
        if w != -1 and new_w != w:
            return False
        if w == -1 and not (1 <= new_w <= LIMIT):
            return False
        adj[a].append((b, new_w))
        adj[b].append((a, new_w))

    inf = 10 ** 30
    dist = [inf] * n
    dist[args["source"]] = 0
    heap = [(0, args["source"])]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in adj[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (dist[v], v))
    return dist[args["destination"]] == args["target"]
