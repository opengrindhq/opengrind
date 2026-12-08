def large_group_positions(s: str) -> list[list[int]]:
    result = []
    start = 0
    n = len(s)
    for i in range(n):
        if s[i] != s[start]:
            if i - start >= 3:
                result.append([start, i - 1])
            start = i
    return result
