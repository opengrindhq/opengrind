def count_complete_day_pairs(hours: list[int]) -> int:
    pairs = 0
    n = len(hours)
    for i in range(n - 1):
        for j in range(i + 1, n):
            combined = hours[i] + hours[j]
            over = combined % 24  # hours past the last whole day
            if over == 0:
                pairs += 1
    return pairs
