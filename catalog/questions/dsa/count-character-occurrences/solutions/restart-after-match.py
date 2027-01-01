def count_char(s: str, c: str) -> int:
    counted = [False] * len(s)
    count = 0
    found = True
    while found:
        found = False
        for i in range(len(s)):
            if s[i] == c and not counted[i]:
                counted[i] = True
                count += 1
                found = True
                break
    return count
