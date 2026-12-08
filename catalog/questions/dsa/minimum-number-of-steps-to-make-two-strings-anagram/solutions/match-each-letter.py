def min_steps(s, t):
    used = [False] * len(t)
    kept = 0
    for ch in s:
        for j in range(len(t)):
            if not used[j] and t[j] == ch:
                used[j] = True
                kept += 1
                break
    return len(t) - kept
