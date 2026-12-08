def max_weight(weights: list[int]) -> int:
    n = len(weights)
    best = list(weights)
    for i in range(n):
        for j in range(i):
            if weights[j] < weights[i] and best[j] + weights[i] > best[i]:
                best[i] = best[j] + weights[i]
    return max(best)
