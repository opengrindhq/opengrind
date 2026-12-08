def num_decodings(s: str) -> int:
    before = 1                      # ways to decode the empty prefix
    ways = 1 if s[0] != "0" else 0  # ways to decode the prefix of one digit
    for i in range(1, len(s)):
        now = 0
        if s[i] != "0":
            now += ways
        if 10 <= int(s[i - 1:i + 1]) <= 26:
            now += before
        before, ways = ways, now
    return ways
