def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    ahead = 0  # how many positions from start to end are reachable
    for i in range(1, n):
        start = max(0, i - max_jump)
        end = i - min_jump
        if end >= 0 and reachable[end]:
            ahead += 1
        if start > 0 and reachable[start - 1]:
            ahead -= 1
        reachable[i] = s[i] == "0" and ahead > 0
    return reachable[n - 1]
