def friend_requests(n, restrictions, requests):
    # Wrong on purpose: refuses only the requests that are themselves forbidden, and ignores chains of friends.
    banned = set()
    for x, y in restrictions:
        banned.add((x, y))
        banned.add((y, x))
    group = list(range(n))
    result = []
    for u, v in requests:
        if (u, v) in banned:
            result.append(False)
            continue
        result.append(True)
        gu, gv = group[u], group[v]
        for p in range(n):
            if group[p] == gv:
                group[p] = gu
    return result
