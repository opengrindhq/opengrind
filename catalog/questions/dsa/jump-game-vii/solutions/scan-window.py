def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    for i in range(1, n):
        # A jump to i can start at any position from start to end. While end is negative, there is none.
        start = max(0, i - max_jump)
        end = i - min_jump
        if s[i] == "1":
            continue
        for j in range(start, end + 1):
            if reachable[j]:
                reachable[i] = True
                break
    return reachable[n - 1]
