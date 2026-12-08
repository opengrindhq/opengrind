def max_satisfaction(satisfaction: list[int]) -> int:
    satisfaction.sort()
    total = 0
    for i, score in enumerate(satisfaction, 1):
        total += i * score
    return total
