def smallest_subsequence(s: str, k: int, letter: str, repetition: int) -> str:
    # Wrong on purpose: drops any larger character whenever the length can still be reached,
    # even a copy of letter that the quota needs.
    n = len(s)
    kept: list[str] = []
    for i, c in enumerate(s):
        while kept and kept[-1] > c and len(kept) - 1 + (n - i) >= k:
            kept.pop()
        if len(kept) < k:
            kept.append(c)
    return "".join(kept)
