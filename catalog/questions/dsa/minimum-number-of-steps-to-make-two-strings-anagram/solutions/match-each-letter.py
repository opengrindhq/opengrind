def min_steps(s: str, t: str) -> int:
    used = [False] * len(t)
    kept = 0  # letters of t that have a partner in s
    for letter in s:
        for j in range(len(t)):
            if not used[j] and t[j] == letter:
                used[j] = True
                kept += 1
                break
    return len(t) - kept  # each letter without a partner takes one step
