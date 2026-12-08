def friends_of_friends(users: int, left: list[int], right: list[int], source: int) -> list[int]:
    # Wrong on purpose: direct friends are left in the result.
    adj = [[] for _ in range(users)]
    for a, b in zip(left, right):
        adj[a].append(b)
        adj[b].append(a)
    first = adj[source]
    result = set()
    for f in first:
        result.update(adj[f])
    result.discard(source)
    return sorted(result)
