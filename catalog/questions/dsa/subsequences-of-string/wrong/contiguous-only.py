def subsequences(s: str) -> list[str]:
    # Wrong on purpose: only contiguous pieces, which are substrings rather than subsequences.
    out = []
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            out.append(s[i:j])
    return out
