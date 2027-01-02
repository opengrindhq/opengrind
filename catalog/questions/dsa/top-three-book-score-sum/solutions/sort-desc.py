def top_three_sum(names: list[str], scores: list[int]) -> int:
    ordered = sorted(scores, reverse=True)
    total = 0
    for i in range(3):
        total += ordered[i]
    return total
