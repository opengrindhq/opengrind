import heapq


def min_cost_route(grid: list[list[str]]) -> list[int]:
    rows, cols = len(grid), len(grid[0])
    sr, sc = next((r, row.index('S')) for r, row in enumerate(grid) if 'S' in row)
    best = [[None] * cols for _ in range(rows)]  # the smallest (charges, battery, moves) to each cell
    best[sr][sc] = (0, 0, 0)
    heap = [((0, 0, 0), sr, sc)]  # (cost, row, column)
    while heap:
        cost, r, c = heapq.heappop(heap)
        tried = []  # only for the pictures: each neighbour's row, column, cost this way, best before
        if cost > best[r][c]:
            continue
        if grid[r][c] == 'T':
            return list(cost)
        charges, battery, moves = cost
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                nxt = (charges + 1, battery, moves + 1) if grid[nr][nc] == 'C' else (charges, battery + 1, moves + 1)
                tried.append((nr, nc, nxt, best[nr][nc]))
                # Tuples compare left to right, so the first number that differs decides.
                if best[nr][nc] is None or nxt < best[nr][nc]:
                    best[nr][nc] = nxt
                    heapq.heappush(heap, (nxt, nr, nc))
    return []
