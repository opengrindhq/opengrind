def max_profit_assignment(difficulty: list[int], profit: list[int], worker: list[int]) -> int:
    total = 0
    for ability in worker:
        best = 0
        for d, p in zip(difficulty, profit):
            if d <= ability and p > best:
                best = p
        total += best
    return total
