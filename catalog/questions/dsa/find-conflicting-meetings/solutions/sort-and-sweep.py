def find_conflicting_meetings(meetings: list[list[int]]) -> list[int]:
    n = len(meetings)
    order = sorted(range(n), key=lambda i: meetings[i][0])
    ans = [-1] * n
    best = -1
    for p, i in enumerate(order):
        s, e = meetings[i]
        if best != -1 and meetings[best][1] > s:
            ans[i] = best
        if best == -1 or e > meetings[best][1]:
            best = i
        if ans[i] == -1 and p + 1 < n and meetings[order[p + 1]][0] < e:
            ans[i] = order[p + 1]
    return ans
