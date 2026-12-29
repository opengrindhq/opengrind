def partition_users(events: list[list[str]], n: int) -> list[list[str]]:
    links = set()  # the pairs linked right now
    count = {}
    for action, a, b in events:
        count.setdefault(a, 0)  # every user named gets a place, linked or not
        count.setdefault(b, 0)
        key = (a, b) if a < b else (b, a)  # one name for the pair, whichever user comes first
        if action == 'CONNECT':
            links.add(key)
        else:
            links.discard(key)
    for first, second in links:
        count[first] += 1
        count[second] += 1
    fewer = []
    more = []
    for user, total in count.items():
        if total < n:
            fewer.append(user)
        else:
            more.append(user)
    return [fewer, more]
