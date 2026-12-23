def num_distinct(s: str, t: str) -> int:
    # From letter i of s on, with j letters of t already picked: how many ways finish t?
    def count(i: int, j: int) -> int:
        if j == len(t):
            return 1
        if len(s) - i < len(t) - j:
            return 0
        choice = "skip"
        skip = count(i + 1, j)
        use = 0
        if s[i] == t[j]:
            choice = "use"
            use = count(i + 1, j + 1)
        ways = skip + use
        return ways

    return count(0, 0)
