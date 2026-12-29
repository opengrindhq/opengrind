def longest_repeat_apart(s: str) -> str:
    n = len(s)
    best_len = 0
    best_start = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            gap = j - i
            k = 0
            # Stop at the gap: one more letter and the first copy would run into the second.
            while k < gap and j + k < n and s[i + k] == s[j + k]:
                k += 1
            if k > best_len:
                best_len = k
                best_start = i
    return s[best_start:best_start + best_len] if best_len > 0 else "-1"
