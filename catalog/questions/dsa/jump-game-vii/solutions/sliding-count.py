def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    # Reachable positions inside the range [i - max_jump, i - min_jump] for the current i.
    ahead = 0
    for i in range(1, n):
        if i >= min_jump and reachable[i - min_jump]:
            ahead += 1
        if i > max_jump and reachable[i - max_jump - 1]:
            ahead -= 1
        reachable[i] = s[i] == "0" and ahead > 0
    return reachable[n - 1]
