def friend_requests(n, restrictions, requests):
    group = list(range(n))
    result = []
    for u, v in requests:
        gu, gv = group[u], group[v]
        if gu == gv:
            result.append(True)
            continue
        ok = True
        for x, y in restrictions:
            gx, gy = group[x], group[y]
            if (gx == gu and gy == gv) or (gx == gv and gy == gu):
                ok = False
                break
        result.append(ok)
        if ok:
            for p in range(n):
                if group[p] == gv:
                    group[p] = gu
    return result
