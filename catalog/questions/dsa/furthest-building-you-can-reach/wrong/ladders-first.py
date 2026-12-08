def furthest_building(heights: list[int], bricks: int, ladders: int) -> int:
    # Wrong on purpose: spends ladders on the first climbs met, then pays with bricks.
    for i in range(len(heights) - 1):
        climb = heights[i + 1] - heights[i]
        if climb <= 0:
            continue
        if ladders > 0:
            ladders -= 1
        elif bricks >= climb:
            bricks -= climb
        else:
            return i
    return len(heights) - 1
