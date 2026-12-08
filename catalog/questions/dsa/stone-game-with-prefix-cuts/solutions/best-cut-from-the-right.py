def score_difference(stones: list[int]) -> int:
    n = len(stones)
    prefix = [0] * n
    total = 0
    for i, value in enumerate(stones):
        total += value
        prefix[i] = total
    best = prefix[n - 1]
    for i in range(n - 2, 0, -1):
        best = max(best, prefix[i] - best)
    return best
