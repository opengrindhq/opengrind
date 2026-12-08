import heapq


def swim_in_water(grid: list[list[int]]) -> int:
    # Wrong on purpose: takes the route with the lowest total height, then reports the highest cell on it.
    n = len(grid)
    cost = {(0, 0): grid[0][0]}
    parent = {(0, 0): None}
    heap = [(grid[0][0], 0, 0)]
    while heap:
        total, r, c = heapq.heappop(heap)
        if total > cost[(r, c)]:
            continue
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n:
                new_total = total + grid[nr][nc]
                if (nr, nc) not in cost or new_total < cost[(nr, nc)]:
                    cost[(nr, nc)] = new_total
                    parent[(nr, nc)] = (r, c)
                    heapq.heappush(heap, (new_total, nr, nc))
    peak = 0
    cell = (n - 1, n - 1)
    while cell is not None:
        peak = max(peak, grid[cell[0]][cell[1]])
        cell = parent[cell]
    return peak
