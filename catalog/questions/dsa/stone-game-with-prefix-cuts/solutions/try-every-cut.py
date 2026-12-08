def score_difference(stones: list[int]) -> int:
    n = len(stones)
    prefix = []
    total = 0
    for value in stones:
        total += value
        prefix.append(total)
    worth = [0] * n
    for j in range(n - 2, 0, -1):
        worth[j] = max(prefix[k] - worth[k] for k in range(j + 1, n))
    return max(prefix[k] - worth[k] for k in range(1, n))
