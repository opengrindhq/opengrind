import heapq


def min_path_cost(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    best = [[None] * cols for _ in range(rows)]
    best[0][0] = grid[0][0]
    heap = [(grid[0][0], 0, 0)]
    while heap:
        cost, r, c = heapq.heappop(heap)
        if (r, c) == (rows - 1, cols - 1):
            return cost
        if cost > best[r][c]:
            continue
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                total = cost + grid[nr][nc]
                if best[nr][nc] is None or total < best[nr][nc]:
                    best[nr][nc] = total
                    heapq.heappush(heap, (total, nr, nc))
    return best[rows - 1][cols - 1]
