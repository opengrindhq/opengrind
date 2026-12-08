import heapq


def furthest_building(heights: list[int], bricks: int, ladders: int) -> int:
    # Wrong on purpose: the heap method, but downhill steps are pushed too.
    covered: list[int] = []
    for i in range(len(heights) - 1):
        climb = heights[i + 1] - heights[i]
        heapq.heappush(covered, climb)
        if len(covered) > ladders:
            bricks -= heapq.heappop(covered)
            if bricks < 0:
                return i
    return len(heights) - 1
