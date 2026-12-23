import heapq


def furthest_building(heights: list[int], bricks: int, ladders: int) -> int:
    # Min-heap of the climbs currently covered by ladders.
    covered: list[int] = []
    for i in range(len(heights) - 1):
        climb = heights[i + 1] - heights[i]
        if climb <= 0:
            continue
        heapq.heappush(covered, climb)
        if len(covered) > ladders:
            smallest = heapq.heappop(covered)
            bricks -= smallest  # it gives up its ladder
            if bricks < 0:
                return i
    return len(heights) - 1
