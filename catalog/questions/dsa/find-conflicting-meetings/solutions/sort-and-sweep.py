def find_conflicting_meetings(meetings: list[list[int]]) -> list[int]:
    n = len(meetings)
    order = sorted(range(n), key=lambda i: meetings[i][0])
    ans = [-1] * n
    best, latest = -1, -1
    for p, i in enumerate(order):
        s, e = meetings[i]
        following = order[p + 1] if p + 1 < n else -1
        if best != -1 and latest > s:
            ans[i] = best
        if best == -1 or e > latest:
            best, latest = i, e
        if ans[i] == -1 and following != -1 and meetings[following][0] < e:
            ans[i] = following
    return ans
