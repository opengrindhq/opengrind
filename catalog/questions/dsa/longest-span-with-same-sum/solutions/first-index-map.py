def longest_span(a1: list[int], a2: list[int]) -> int:
    first = {0: -1}
    total = 0
    best = 0
    for k in range(len(a1)):
        total += a1[k] - a2[k]
        if total in first:
            best = max(best, k - first[total])
        else:
            first[total] = k
    return best
