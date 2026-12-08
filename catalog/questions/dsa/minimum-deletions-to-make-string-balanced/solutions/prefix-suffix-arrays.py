def minimum_deletions(s: str) -> int:
    n = len(s)
    # b_before[k] counts the b's in s[:k]; a_after[k] counts the a's in s[k:].
    b_before = [0] * (n + 1)
    for i, ch in enumerate(s):
        b_before[i + 1] = b_before[i] + (ch == "b")
    a_after = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        a_after[i] = a_after[i + 1] + (s[i] == "a")
    return min(b_before[k] + a_after[k] for k in range(n + 1))
