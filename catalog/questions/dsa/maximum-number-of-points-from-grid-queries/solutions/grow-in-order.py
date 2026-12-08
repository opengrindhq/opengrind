import heapq


def max_points(grid, queries):
    rows, cols = len(grid), len(grid[0])
    order = sorted(range(len(queries)), key=lambda i: queries[i])
    answer = [0] * len(queries)
    seen = [[False] * cols for _ in range(rows)]
    seen[0][0] = True
    edge = [(grid[0][0], 0, 0)]
    collected = 0
    for i in order:
        while edge and edge[0][0] < queries[i]:
            _, r, c = heapq.heappop(edge)
            collected += 1
            for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
                if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc]:
                    seen[nr][nc] = True
                    heapq.heappush(edge, (grid[nr][nc], nr, nc))
        answer[i] = collected
    return answer
