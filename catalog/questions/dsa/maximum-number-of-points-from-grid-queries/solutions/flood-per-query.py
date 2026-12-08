from collections import deque


def max_points(grid, queries):
    rows, cols = len(grid), len(grid[0])
    answer = []
    for limit in queries:
        if grid[0][0] >= limit:
            answer.append(0)
            continue
        seen = [[False] * cols for _ in range(rows)]
        seen[0][0] = True
        queue = deque([(0, 0)])
        count = 0
        while queue:
            r, c = queue.popleft()
            count += 1
            for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
                if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and grid[nr][nc] < limit:
                    seen[nr][nc] = True
                    queue.append((nr, nc))
        answer.append(count)
    return answer
