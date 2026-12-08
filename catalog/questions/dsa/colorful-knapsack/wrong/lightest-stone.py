def fill_knapsack(m, capacity, weights, colors):
    lightest = {}
    for w, c in zip(weights, colors):
        if c not in lightest or w < lightest[c]:
            lightest[c] = w
    if len(lightest) < m:
        return -1
    total = sum(lightest.values())
    return capacity - total if total <= capacity else -1
