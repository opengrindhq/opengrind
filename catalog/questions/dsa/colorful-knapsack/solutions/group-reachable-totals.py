def fill_knapsack(m, capacity, weights, colors):
    groups = [[] for _ in range(m)]
    for w, c in zip(weights, colors):
        groups[c - 1].append(w)
    # reachable[t] is True when some pick of one stone from each color handled so far weighs exactly t.
    reachable = [False] * (capacity + 1)
    reachable[0] = True
    for group in groups:
        if not group:
            return -1
        following = [False] * (capacity + 1)
        for t in range(capacity + 1):
            if reachable[t]:
                for w in group:
                    total = t + w
                    if total <= capacity:
                        following[total] = True
        reachable = following
    for best in range(capacity, -1, -1):
        if reachable[best]:
            return capacity - best
    return -1
