def furthest_building(heights: list[int], bricks: int, ladders: int) -> int:
    # most[j]: the most bricks left after the climbs so far, having used exactly j ladders. -1 means impossible.
    most = [-1] * (ladders + 1)
    most[0] = bricks
    for i in range(len(heights) - 1):
        climb = heights[i + 1] - heights[i]
        nxt = [-1] * (ladders + 1)
        for used, left in enumerate(most):
            if left < 0:
                continue
            if climb <= 0:
                nxt[used] = max(nxt[used], left)
                continue
            if left >= climb:
                nxt[used] = max(nxt[used], left - climb)
            if used < ladders:
                nxt[used + 1] = max(nxt[used + 1], left)
        if max(nxt) < 0:
            return i
        most = nxt
    return len(heights) - 1
