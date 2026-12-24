def max_envelopes(envelopes: list[list[int]]) -> int:
    ordered = sorted(envelopes, key=lambda e: (e[0], -e[1]))
    n = len(ordered)
    # best[i] is the size of the largest nest whose outermost envelope is ordered[i].
    best = [0] * n
    for i in range(n):
        w, h = ordered[i]
        inside = 0  # the largest nest that fits inside this envelope
        for j in range(i):
            if ordered[j][0] < w and ordered[j][1] < h:
                inside = max(inside, best[j])
        best[i] = inside + 1
    return max(best)
