def minimum_length(s: str) -> int:
    while True:
        if len(s) < 2 or s[0] != s[-1]:
            return len(s)
        mark = s[0]
        if s.count(mark) == len(s):
            return 0
        first = 0
        while s[first] == mark:
            first += 1
        last = len(s) - 1
        while s[last] == mark:
            last -= 1
        s = s[first:last + 1]
