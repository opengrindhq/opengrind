def top_three_sum(names: list[str], scores: list[int]) -> int:
    # Wrong on purpose: repeated scores are treated as one, as if they were the same book.
    ordered = sorted(set(scores), reverse=True)
    total = 0
    for i in range(min(3, len(ordered))):
        total += ordered[i]
    return total
