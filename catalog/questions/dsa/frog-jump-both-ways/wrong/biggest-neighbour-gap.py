def max_jump(stones):
    # Wrong on purpose: takes the biggest gap between neighbouring stones.
    return max(b - a for a, b in zip(stones, stones[1:]))
