def max_jump(stones: list[int]) -> int:
    # With two stones the only gap is the first one; otherwise the largest gap between stones two places apart wins.
    best = stones[1] - stones[0]
    for i in range(2, len(stones)):
        best = max(best, stones[i] - stones[i - 2])
    return best
