import heapq


def min_cost_route(grid: list[list[str]]) -> list[int]:
    rows, cols = len(grid), len(grid[0])
    start = target = (0, 0)
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 'S':
                start = (r, c)
            elif grid[r][c] == 'T':
                target = (r, c)
    best = {start: (0, 0, 0)}
    heap = [((0, 0, 0), start)]
    while heap:
        cost, (r, c) = heapq.heappop(heap)
        if cost > best[(r, c)]:
            continue
        if (r, c) == target:
            return list(cost)
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols:
                if grid[nr][nc] == 'C':
                    step = (1, 0, 1)
                else:
                    step = (0, 1, 1)
                nxt = (cost[0] + step[0], cost[1] + step[1], cost[2] + step[2])
                if (nr, nc) not in best or nxt < best[(nr, nc)]:
                    best[(nr, nc)] = nxt
                    heapq.heappush(heap, (nxt, (nr, nc)))
    return []
