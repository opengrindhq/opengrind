def min_lamps(s: str) -> int:
    # Wrong on purpose: at each dark cell, put the lamp on the free cell to its left when there is one.
    n = len(s)
    lit = [False] * n
    for i, c in enumerate(s):
        if c == '*':
            for j in (i - 1, i, i + 1):
                if 0 <= j < n:
                    lit[j] = True
    count = 0
    for i in range(n):
        if lit[i]:
            continue
        count += 1
        spot = i - 1 if i > 0 and s[i - 1] == '.' else i
        for j in (spot - 1, spot, spot + 1):
            if 0 <= j < n:
                lit[j] = True
    return count
