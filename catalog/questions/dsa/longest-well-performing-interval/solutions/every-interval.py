def longest_well_performing(hours: list[int]) -> int:
    best = 0
    n = len(hours)
    for i in range(n):
        score = 0
        for j in range(i, n):
            score += 1 if hours[j] > 8 else -1
            if score > 0:
                best = max(best, j - i + 1)
    return best
