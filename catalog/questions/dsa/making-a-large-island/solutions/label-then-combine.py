from collections import deque


def largest_island(grid: list[list[int]]) -> int:
    n = len(grid)
    label = [[0] * n for _ in range(n)]  # 0 means no island yet; islands are numbered from 1
    sizes = [0]  # sizes[k] is the size of island k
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
    best = max(sizes)  # the answer if nothing is flipped, which covers the all-ones grid
    for i in range(n):
        for j in range(n):
            if grid[i][j] == 0:
                # Count each island once, even when several sides of this zero touch it.
                seen = set()
                for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                    if 0 <= ni < n and 0 <= nj < n and label[ni][nj]:
                        seen.add(label[ni][nj])
                total = 1 + sum(sizes[k] for k in seen)
                best = max(best, total)
    return best
