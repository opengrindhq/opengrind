def min_expected_time(probs: list[float]) -> float:
    n = len(probs)
    p = sorted(probs, reverse=True)
    best = float('inf')
    tree = [["", 0, []]]  # the root. Each node is a code, its time, and its two children once it has split
    leaves = list(tree)

    def price():
        # The likeliest symbol takes the quickest code, and so on down.
        nonlocal best
        quickest = sorted(leaves, key=lambda leaf: leaf[1])
        shares = [p[i] * quickest[i][1] for i in range(n)]
        cost = sum(shares)
        best = min(best, cost)

    def grow(i):
        # Leaves before i are settled. Leaf i stays a leaf, or splits into an A child and a B child.
        if i == n:
            price()
            return
        if i + 1 < len(leaves) or i + 1 == n:  # the last leaf must split while there are too few
            grow(i + 1)
        if len(leaves) < n:
            leaf = leaves[i]
            code, time, children = leaf
            if not children:
                children += [[code + "A", time + 1, []], [code + "B", time + 2, []]]
            leaves[i:i + 1] = children
            grow(i)
            leaves[i:i + 2] = [leaf]

    grow(0)
    return round(best, 5)
