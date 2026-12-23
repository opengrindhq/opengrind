from collections import deque


def minimum_effort_path(heights: list[list[int]]) -> int:
    rows, cols = len(heights), len(heights[0])

    def flood(limit: int) -> set[tuple[int, int]]:
        # The cells found from the top-left over steps of at most limit. It stops at the corner.
        reached = {(0, 0)}
        queue = deque([(0, 0)])
        while queue:
            r, c = queue.popleft()
            if (r, c) == (rows - 1, cols - 1):
                break
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if 0 <= nr < rows and 0 <= nc < cols and (nr, nc) not in reached:
                    step = abs(heights[nr][nc] - heights[r][c])
                    if step <= limit:
                        reached.add((nr, nc))
                        queue.append((nr, nc))
        return reached

    low = 0
    high = max(max(row) for row in heights) - min(min(row) for row in heights)  # no step is bigger
    while low < high:
        mid = (low + high) // 2
        reached = flood(mid)
        if (rows - 1, cols - 1) in reached:
            high = mid  # every bigger limit works too
        else:
            low = mid + 1  # every smaller limit fails too
    return low
