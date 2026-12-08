def num_decodings(s: str) -> int:
    # Wrong on purpose: the pair check accepts values from 1 to 26, so a pair starting with zero counts too.
    before = 1
    ways = 1 if s[0] != "0" else 0
    for i in range(1, len(s)):
        now = 0
        if s[i] != "0":
            now += ways
        if 1 <= int(s[i - 1:i + 1]) <= 26:
            now += before
        before, ways = ways, now
    return ways
