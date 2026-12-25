def minimum_deletions(s: str) -> int:
    n = len(s)
    # b_before[k] counts the b's in the first k letters.
    b_before = [0] * (n + 1)
    for i in range(n):
        b_before[i + 1] = b_before[i] + (1 if s[i] == "b" else 0)
    # a_after[k] counts the a's from position k to the end.
    a_after = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        a_after[i] = a_after[i + 1] + (1 if s[i] == "a" else 0)
    best = n
    for split in range(n + 1):
        b_left = b_before[split]
        a_right = a_after[split]
        cost = b_left + a_right
        best = min(best, cost)
    return best
