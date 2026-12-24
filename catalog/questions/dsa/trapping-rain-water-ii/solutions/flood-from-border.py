import heapq


def trap_rain_water(height_map: list[list[int]]) -> int:
    rows, cols = len(height_map), len(height_map[0])
    # Every border cell is reached from the start, and waits at its own height.
    seen = [[r in (0, rows - 1) or c in (0, cols - 1) for c in range(cols)] for r in range(rows)]
    heap = [(height_map[r][c], r, c) for r in range(rows) for c in range(cols) if seen[r][c]]
    heapq.heapify(heap)

    total = 0
    while heap:
        level, r, c = heapq.heappop(heap)
        beside = ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
        new = [(nr, nc) for nr, nc in beside if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc]]
        for nr, nc in new:
            seen[nr][nc] = True
            h = height_map[nr][nc]
            surface = max(level, h)  # the water level here, or the bare cell's own height
            water = surface - h
            total += water
            reached = (surface, nr, nc)
            heapq.heappush(heap, reached)
    return total
