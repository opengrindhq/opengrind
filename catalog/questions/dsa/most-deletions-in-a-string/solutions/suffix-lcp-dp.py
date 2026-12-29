def max_delete_operations(s):
    n = len(s)
    best = [0] * n  # best[i]: the most operations for the letters from place i on
    below = [0] * (n + 1)  # the row of match for place i + 1
    for i in range(n - 1, -1, -1):
        match = [0] * (n + 1)  # match[j]: how many letters in a row are the same from i and from j
        for j in range(i + 1, n):
            if s[i] == s[j]:
                after = below[j + 1]
                same = 1 + after
                match[j] = same
        best[i] = 1  # delete everything from place i on
        for size in range(1, (n - i) // 2 + 1):
            rest = i + size
            if match[rest] >= size:
                total = 1 + best[rest]
                best[i] = max(best[i], total)
        below = match
    return best[0]
