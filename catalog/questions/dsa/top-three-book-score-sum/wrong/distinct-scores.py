def top_three_sum(names: list[str], scores: list[int]) -> int:
    # Wrong on purpose: equal scores are treated as one, as if they were the same book.
    return sum(sorted(set(scores), reverse=True)[:3])
