from collections import deque


def largest_island(grid: list[list[int]]) -> int:
    # Wrong on purpose: when measuring a zero, only looks at the neighbours to its right and below.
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
    best = max(sizes)
    for i in range(n):
        for j in range(n):
            if grid[i][j] == 0:
                seen = set()
                for ni, nj in ((i, j + 1), (i + 1, j)):
                    if 0 <= ni < n and 0 <= nj < n and label[ni][nj]:
                        seen.add(label[ni][nj])
                best = max(best, 1 + sum(sizes[k] for k in seen))
    return best
