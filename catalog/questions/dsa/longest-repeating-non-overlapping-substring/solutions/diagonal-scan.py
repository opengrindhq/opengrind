def longest_repeat_apart(s: str) -> str:
    n = len(s)
    best_len = 0
    best_start = 0
    for d in range(1, n):
        run = 0
        for i in range(n - d):
            if s[i] == s[i + d]:
                run += 1
                k = min(run, d)
                if k > best_len:
                    best_len = k
                    best_start = i - k + 1
            else:
                run = 0
    return s[best_start:best_start + best_len] if best_len > 0 else "-1"
