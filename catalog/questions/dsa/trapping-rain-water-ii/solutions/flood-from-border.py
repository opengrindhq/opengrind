import heapq


def trap_rain_water(height_map: list[list[int]]) -> int:
    rows, cols = len(height_map), len(height_map[0])
    seen = [[False] * cols for _ in range(rows)]
    heap = []
    for r in range(rows):
        for c in range(cols):
            if r in (0, rows - 1) or c in (0, cols - 1):
                heapq.heappush(heap, (height_map[r][c], r, c))
                seen[r][c] = True

    total = 0
    while heap:
        level, r, c = heapq.heappop(heap)
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc]:
                seen[nr][nc] = True
                h = height_map[nr][nc]
                total += max(0, level - h)
                heapq.heappush(heap, (max(level, h), nr, nc))
    return total
