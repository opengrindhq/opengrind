def max_jump(stones):
    # Wrong on purpose: lands on every stone going out, so the way back is one jump over them all.
    biggest_gap = max(b - a for a, b in zip(stones, stones[1:]))
    way_back = stones[-1] - stones[0]
    return max(biggest_gap, way_back)
