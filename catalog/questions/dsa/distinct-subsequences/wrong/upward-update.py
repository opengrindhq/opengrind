def num_distinct(s, t):
    # Wrong on purpose: the prefixes are updated from the shortest up, so one letter can be used twice.
    ways = [1] + [0] * len(t)
    for ch in s:
        for j in range(1, len(t) + 1):
            if ch == t[j - 1]:
                ways[j] += ways[j - 1]
    return ways[len(t)]
