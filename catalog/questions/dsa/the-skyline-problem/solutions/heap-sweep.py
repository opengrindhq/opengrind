import heapq


def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    events = []
    for left, right, h in buildings:
        events.append((left, -h, right))
        events.append((right, 0, 0))
    events.sort()
    # (negated height, right edge, height), so the tallest is in front; the ground never ends
    heap = [(0, float("inf"), 0)]
    keys = []
    for x, neg_height, right in events:
        while heap[0][1] <= x:
            ended = heapq.heappop(heap)
        if neg_height:
            heapq.heappush(heap, (neg_height, right, -neg_height))
        height = heap[0][2]
        if keys and keys[-1][1] == height:
            continue
        if keys and keys[-1][0] == x:
            # Never two points at one x. In this order the first edge at x already settles the height.
            keys[-1][1] = height
            if len(keys) > 1 and keys[-2][1] == height:
                keys.pop()
        else:
            keys.append([x, height])
    return keys
