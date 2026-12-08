def check(args, expected, actual):
    adj = args["adj"]
    n = len(adj)
    if not isinstance(actual, list) or sorted(actual) != list(range(n)):
        return False
    pos = {u: i for i, u in enumerate(actual)}
    return all(pos[u] < pos[v] for u in range(n) for v in adj[u])
