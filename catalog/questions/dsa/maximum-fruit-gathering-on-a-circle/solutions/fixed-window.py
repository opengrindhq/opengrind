def max_fruit(fruits: list[int], seconds: int) -> int:
    n = len(fruits)
    k = min(seconds, n)
    if k == 0:
        return 0
    total = sum(fruits[:k])
    best = total
    for start in range(1, n):
        total += fruits[(start + k - 1) % n] - fruits[start - 1]
        best = max(best, total)
    return best
