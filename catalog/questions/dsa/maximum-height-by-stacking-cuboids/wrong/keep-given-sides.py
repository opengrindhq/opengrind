def max_height(cuboids):
    # Wrong on purpose: each box keeps the sides it was given, so it cannot be turned.
    boxes = sorted(cuboids, reverse=True)
    best = []
    for i, (w, l, h) in enumerate(boxes):
        under = 0
        for j in range(i):
            wj, lj, hj = boxes[j]
            if wj >= w and lj >= l and hj >= h:
                under = max(under, best[j])
        best.append(under + h)
    return max(best)
