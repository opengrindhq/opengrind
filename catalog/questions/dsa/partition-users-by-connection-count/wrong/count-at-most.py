def partition_users(events: list[list[str]], n: int) -> list[list[str]]:
    # Wrong on purpose: a user with exactly n links is put in the first list.
    links = set()
    users = set()
    for action, a, b in events:
        users.add(a)
        users.add(b)
        key = (a, b) if a < b else (b, a)
        if action == 'CONNECT':
            links.add(key)
        else:
            links.discard(key)
    count = {u: 0 for u in users}
    for a, b in links:
        count[a] += 1
        count[b] += 1
    fewer = [u for u in users if count[u] <= n]
    more = [u for u in users if count[u] > n]
    return [fewer, more]
