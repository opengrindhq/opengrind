def friend_requests(n, restrictions, requests):
    group = list(range(n))  # everyone starts alone, labelled with their own number
    answer = []
    for u, v in requests:
        gu, gv = group[u], group[v]
        if gu == gv:  # already linked: nothing new
            answer.append(True)
            continue
        ok = True
        for x, y in restrictions:
            gx, gy = group[x], group[y]
            if (gx == gu and gy == gv) or (gx == gv and gy == gu):
                ok = False  # one person in each group
                break
        answer.append(ok)
        if ok:
            for p in range(n):
                if group[p] == gv:
                    group[p] = gu  # the whole group moves
    return answer
