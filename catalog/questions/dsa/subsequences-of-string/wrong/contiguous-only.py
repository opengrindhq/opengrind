def subsequences(s: str) -> list[str]:
    # Wrong on purpose: only side-by-side pieces, so an answer that skips a letter in the middle is missed.
    out = []
    n = len(s)
    for i in range(n):
        for j in range(i + 1, n + 1):
            out.append(s[i:j])
    return out
