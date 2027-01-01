def count_complete_day_pairs(hours: list[int]) -> int:
    pairs = 0
    for i in range(len(hours) - 1):
        for j in range(i + 1, len(hours)):
            combined = hours[i] + hours[j]
            over = combined % 24  # hours past the last whole day
            if over == 0:
                pairs += 1
    return pairs
