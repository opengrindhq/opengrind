def num_distinct(s, t):
    # Wrong on purpose: a matching letter replaces the count instead of adding to it.
    ways = [1] + [0] * len(t)
    for ch in s:
        for j in range(len(t), 0, -1):
            if ch == t[j - 1]:
                ways[j] = ways[j - 1]
    return ways[len(t)]
