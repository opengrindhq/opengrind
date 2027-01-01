import heapq


def cheapest_trip_home(start_pos: list[int], home_pos: list[int], row_costs: list[int], col_costs: list[int]) -> int:
    rows, cols = len(row_costs), len(col_costs)
    INF = float("inf")
    # best[r][c] is the cheapest known cost to reach that cell.
    best = [[INF] * cols for _ in range(rows)]
    best[start_pos[0]][start_pos[1]] = 0
    heap = [(0, start_pos[0], start_pos[1])]
    while heap:
        cost, r, c = heapq.heappop(heap)
        if r == home_pos[0] and c == home_pos[1]:
            return cost
        # An older, dearer entry for a cell that was already taken.
        if cost > best[r][c]:
            continue
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if nr < 0 or nr >= rows or nc < 0 or nc >= cols:
                continue
            # A move up or down pays for the row it enters. A move left or right pays for the column.
            price = row_costs[nr] if nc == c else col_costs[nc]
            reach = cost + price
            if reach < best[nr][nc]:
                best[nr][nc] = reach
                heapq.heappush(heap, (reach, nr, nc))
    return -1
