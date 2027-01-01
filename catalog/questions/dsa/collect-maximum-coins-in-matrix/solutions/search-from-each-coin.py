from collections import deque


def max_coins(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])
    coins = [(r, c) for r in range(m) for c in range(n) if matrix[r][c]]
    count = 0
    for r, c in coins:
        # Search outward through joined coins from this one until some coin lies on the edge.
        seen = {(r, c)}
        queue = deque([(r, c)])
        while queue:
            y, x = queue.popleft()
            if y == 0 or x == 0 or y == m - 1 or x == n - 1:
                count += 1
                break
            joined = [
                (ny, nx)
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1))
                if matrix[ny][nx] and (ny, nx) not in seen
            ]
            seen.update(joined)
            queue.extend(joined)
    return count
