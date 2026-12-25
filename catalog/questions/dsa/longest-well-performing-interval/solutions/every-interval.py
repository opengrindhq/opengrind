def longest_well_performing(hours: list[int]) -> int:
    best = 0
    n = len(hours)
    for i in range(n):
        score = 0
        longest = 0  # the longest good interval with exactly i days before it
        for j in range(i, n):
            score += 1 if hours[j] > 8 else -1
            if score > 0:
                longest = j - i + 1
        best = max(best, longest)
    return best
