def partition_users(events: list[list[str]], n: int) -> list[list[str]]:
    # Wrong on purpose: every event changes the counts, even one that changes no link.
    count = {}
    for action, a, b in events:
        change = 1 if action == 'CONNECT' else -1
        count[a] = count.get(a, 0) + change
        count[b] = count.get(b, 0) + change
    fewer = [user for user in count if count[user] < n]
    more = [user for user in count if count[user] >= n]
    return [fewer, more]
