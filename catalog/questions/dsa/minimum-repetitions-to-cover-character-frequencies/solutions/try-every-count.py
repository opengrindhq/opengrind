def min_repeats(s: str, n: int) -> int:
    freq = [0] * 26
    for ch in s:
        freq[ord(ch) - ord('a')] += 1
    counts = [c for c in freq if c > 0]
    x = 1
    while True:
        # With x equal copies, one copy needs each letter's count divided by x, rounded up.
        shares = [(c + x - 1) // x for c in counts]
        length = sum(shares)
        if length <= n:
            return x
        x += 1
