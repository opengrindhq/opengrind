def tallest_stack(height: list[int], width: list[int], length: list[int]) -> int:
    # An item is one way a box can lie: short side of the base, long side of the base, height.
    items = []
    for h, w, l in zip(height, width, length):
        a, b, c = sorted([h, w, l])
        items.append((a, b, c))
        items.append((a, c, b))
        items.append((b, c, a))
    items.sort(reverse=True)
    best = [0] * len(items)
    for i, (p, q, r) in enumerate(items):
        under = 0
        for j in range(i):
            pj, qj, _ = items[j]
            # Item j can hold item i only if both of its base sides are strictly larger.
            if pj > p and qj > q:
                under = max(under, best[j])
        best[i] = under + r
    return max(best)
