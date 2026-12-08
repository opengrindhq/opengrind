def furthest_building(heights: list[int], bricks: int, ladders: int) -> int:
    # Wrong on purpose: pays with bricks whenever they cover the climb, and uses a ladder otherwise.
    for i in range(len(heights) - 1):
        climb = heights[i + 1] - heights[i]
        if climb <= 0:
            continue
        if bricks >= climb:
            bricks -= climb
        elif ladders > 0:
            ladders -= 1
        else:
            return i
    return len(heights) - 1
