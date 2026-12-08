def max_revenue(m, billboards, revenue, x):
    # Wrong on purpose: the skip-one-neighbour recurrence, ignoring how far apart the positions are.
    order = sorted(range(len(billboards)), key=lambda i: billboards[i])
    rev = [revenue[i] for i in order]
    prev2, prev1 = 0, 0
    for r in rev:
        prev2, prev1 = prev1, max(prev1, prev2 + r)
    return prev1
