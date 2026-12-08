def count_complete_day_pairs(hours: list[int]) -> int:
    n = len(hours)
    return sum(1 for i in range(n) for j in range(i + 1, n) if (hours[i] + hours[j]) % 24 == 0)
