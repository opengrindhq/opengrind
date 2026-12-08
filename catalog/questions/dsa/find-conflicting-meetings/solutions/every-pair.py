def find_conflicting_meetings(meetings: list[list[int]]) -> list[int]:
    n = len(meetings)
    ans = []
    for i in range(n):
        s, e = meetings[i]
        found = -1
        for j in range(n):
            if j != i and meetings[j][0] < e and s < meetings[j][1]:
                found = j
                break
        ans.append(found)
    return ans
