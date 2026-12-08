def num_distinct(s: str, t: str) -> int:
    def count(i, j):
        if j == len(t):
            return 1
        if len(s) - i < len(t) - j:
            return 0
        ways = count(i + 1, j)
        if s[i] == t[j]:
            ways += count(i + 1, j + 1)
        return ways
    return count(0, 0)
