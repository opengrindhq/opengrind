def count_complete_day_pairs(hours: list[int]) -> int:
    pairs = 0
    for i in range(len(hours)):
        for j in range(i + 1, len(hours)):
            if hours[i] + hours[j] == 24:
                pairs += 1
    return pairs
