def tallest_stack(height: list[int], width: list[int], length: list[int]) -> int:
    items = []
    for h, w, l in zip(height, width, length):
        a, b, c = sorted([h, w, l])
        items.append((a, b, c))
        items.append((a, c, b))
        items.append((b, c, a))
    items.sort(reverse=True)
    best = [0] * len(items)
    for i, (p, q, r) in enumerate(items):
        top = 0
        for j in range(i):
            pj, qj, _ = items[j]
            # Item j can hold item i only if both of its base sides are strictly larger.
            if pj > p and qj > q:
                top = max(top, best[j])
        best[i] = top + r
    return max(best)
