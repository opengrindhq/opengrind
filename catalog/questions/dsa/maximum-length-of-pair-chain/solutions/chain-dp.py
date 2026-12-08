def find_longest_chain(pairs: list[list[int]]) -> int:
    ordered = sorted(pairs, key=lambda p: p[1])
    best = [1] * len(ordered)
    for i, (left, _) in enumerate(ordered):
        for j in range(i):
            if ordered[j][1] < left:
                best[i] = max(best[i], best[j] + 1)
    return max(best)
