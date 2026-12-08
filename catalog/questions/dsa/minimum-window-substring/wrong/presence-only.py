def min_window(s: str, t: str) -> str:
    # Wrong on purpose: only whether each letter of t is present counts, not how many copies.
    wanted = set(t)
    best = None
    for i in range(len(s)):
        seen = set()
        for j in range(i, len(s)):
            seen.add(s[j])
            if wanted <= seen:
                if best is None or j - i + 1 < len(best):
                    best = s[i:j + 1]
                break
    return "" if best is None else best
