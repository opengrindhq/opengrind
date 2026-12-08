def min_lamps(s: str) -> int:
    # Wrong on purpose: at the first dark cell, put the lamp on that cell itself.
    n = len(s)
    lit = [False] * n
    for i, c in enumerate(s):
        if c == '*':
            for j in (i - 1, i, i + 1):
                if 0 <= j < n:
                    lit[j] = True
    count = 0
    for i in range(n):
        if not lit[i]:
            count += 1
            for j in (i - 1, i, i + 1):
                if 0 <= j < n:
                    lit[j] = True
    return count
