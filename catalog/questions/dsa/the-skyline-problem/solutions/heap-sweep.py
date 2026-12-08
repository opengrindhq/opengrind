import heapq


def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    events = []
    for left, right, height in buildings:
        events.append((left, -height, right))
        events.append((right, 0, 0))
    events.sort()
    heap = [(0, 2**62)]  # (negated height, right edge); the ground never ends
    keys = []
    for x, neg_height, right in events:
        while heap[0][1] <= x:
            heapq.heappop(heap)
        if neg_height:
            heapq.heappush(heap, (neg_height, right))
        height = -heap[0][0]
        if keys and keys[-1][1] == height:
            continue
        if keys and keys[-1][0] == x:
            # Several edges at one x: the last one decides the height there.
            keys[-1][1] = height
            if len(keys) > 1 and keys[-2][1] == height:
                keys.pop()
        else:
            keys.append([x, height])
    return keys
