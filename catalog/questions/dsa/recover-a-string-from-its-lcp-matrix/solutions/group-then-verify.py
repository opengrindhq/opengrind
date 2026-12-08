def find_the_string(lcp):
    n = len(lcp)
    group = [-1] * n
    groups = 0
    for i in range(n):
        if group[i] < 0:
            if groups == 26:
                return ""
            group[i] = groups
            for j in range(i + 1, n):
                if group[j] < 0 and lcp[i][j] > 0:
                    group[j] = groups
            groups += 1
    # Rebuild the table from this word, from the end back, and compare every row with the input.
    below = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        row = [0] * (n + 1)
        for j in range(n - 1, -1, -1):
            if group[i] == group[j]:
                row[j] = below[j + 1] + 1
        if row[:n] != lcp[i]:
            return ""
        below = row
    return "".join(chr(97 + g) for g in group)
