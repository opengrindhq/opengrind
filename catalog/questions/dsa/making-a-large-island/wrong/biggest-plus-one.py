from collections import deque


def largest_island(grid: list[list[int]]) -> int:
    # Wrong on purpose: assumes flipping any zero just adds one to the biggest island.
    n = len(grid)
    label = [[0] * n for _ in range(n)]
    sizes = [0]
    for si in range(n):
        for sj in range(n):
            if grid[si][sj] == 1 and label[si][sj] == 0:
                k = len(sizes)
                sizes.append(0)
                label[si][sj] = k
                queue = deque([(si, sj)])
                while queue:
                    i, j = queue.popleft()
                    sizes[k] += 1
                    for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                        if 0 <= ni < n and 0 <= nj < n and grid[ni][nj] == 1 and label[ni][nj] == 0:
                            label[ni][nj] = k
                            queue.append((ni, nj))
    has_zero = any(0 in row for row in grid)
    return max(sizes) + (1 if has_zero else 0)
