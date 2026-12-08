def max_satisfaction(satisfaction: list[int]) -> int:
    positives = sorted([x for x in satisfaction if x > 0])
    total = 0
    for i, score in enumerate(positives, 1):
        total += i * score
    return total
