def max_weight(weights: list[int]) -> int:
    # Wrong on purpose: follow the longest increasing run, not the heaviest one.
    n = len(weights)
    length = [1] * n
    total = list(weights)
    for i in range(n):
        for j in range(i):
            if weights[j] < weights[i] and length[j] + 1 > length[i]:
                length[i] = length[j] + 1
                total[i] = total[j] + weights[i]
    k = max(range(n), key=lambda i: length[i])
    return total[k]
