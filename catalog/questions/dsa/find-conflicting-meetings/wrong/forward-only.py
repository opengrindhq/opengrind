def find_conflicting_meetings(meetings: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the meetings before each one in start order are checked.
    n = len(meetings)
    order = sorted(range(n), key=lambda i: meetings[i][0])
    ans = [-1] * n
    best = -1
    for i in order:
        s, e = meetings[i]
        if best != -1 and meetings[best][1] > s:
            ans[i] = best
        if best == -1 or e > meetings[best][1]:
            best = i
    return ans
