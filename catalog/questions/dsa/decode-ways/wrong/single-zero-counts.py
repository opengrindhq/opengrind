def num_decodings(s: str) -> int:
    # Wrong on purpose: a lone zero is counted as a piece.
    before = 1
    ways = 1 if s[0] != "0" else 0
    for i in range(1, len(s)):
        now = ways
        if 10 <= int(s[i - 1:i + 1]) <= 26:
            now += before
        before, ways = ways, now
    return ways
