def max_envelopes(envelopes: list[list[int]]) -> int:
    ordered = sorted(envelopes, key=lambda e: (e[0], -e[1]))
    n = len(ordered)
    # best[i] is the largest nest whose innermost envelope is ordered[i].
    best = [1] * n
    for i in range(n):
        for j in range(i):
            if ordered[j][0] < ordered[i][0] and ordered[j][1] < ordered[i][1]:
                best[i] = max(best[i], best[j] + 1)
    return max(best)
