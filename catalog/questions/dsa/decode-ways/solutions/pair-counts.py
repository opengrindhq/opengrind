def num_decodings(s: str) -> int:
    before = 1                      # ways to cut no digits at all: one, cut nothing
    ways = 1 if s[0] != "0" else 0  # ways to cut the first digit
    for i in range(1, len(s)):
        now = 0
        if s[i] != "0":
            now += ways             # the last piece is s[i] alone
        pair = s[i - 1:i + 1]
        if 10 <= int(pair) <= 26:
            now += before           # the last piece is the pair
        before, ways = ways, now
    return ways
