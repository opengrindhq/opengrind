def top_three_sum(names: list[str], scores: list[int]) -> int:
    ordered = sorted(scores, reverse=True)
    return sum(ordered[:3])
