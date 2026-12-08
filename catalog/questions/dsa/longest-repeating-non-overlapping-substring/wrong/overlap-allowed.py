def longest_repeat_apart(s: str) -> str:
    # Wrong on purpose: the two copies may overlap, so the gap is never capped at the length.
    n = len(s)
    best_len = 0
    best_start = 0
    for d in range(1, n):
        run = 0
        for i in range(n - d):
            if s[i] == s[i + d]:
                run += 1
                if run > best_len:
                    best_len = run
                    best_start = i - run + 1
            else:
                run = 0
    return s[best_start:best_start + best_len] if best_len > 0 else "-1"
