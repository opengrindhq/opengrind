def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    for i in range(1, n):
        if s[i] == "1":
            continue
        for j in range(max(0, i - max_jump), i - min_jump + 1):
            if reachable[j]:
                reachable[i] = True
                break
    return reachable[n - 1]
