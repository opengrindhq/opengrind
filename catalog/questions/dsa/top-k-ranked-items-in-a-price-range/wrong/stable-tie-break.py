from collections import deque


def highest_ranked_k_items(grid: list[list[int]], pricing: list[int], start: list[int], k: int) -> list[list[int]]:
    # Wrong on purpose: ties in distance and price keep the order the search reached them in.
    m, n = len(grid), len(grid[0])
    low, high = pricing
    dist = [[-1] * n for _ in range(m)]
    dist[start[0]][start[1]] = 0
    queue = deque([(start[0], start[1])])
    found = []
    while queue:
        r, c = queue.popleft()
        price = grid[r][c]
        if low <= price <= high:
            found.append((dist[r][c], price, r, c))
        for nr, nc in ((r, c + 1), (r + 1, c), (r, c - 1), (r - 1, c)):
            if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] != 0 and dist[nr][nc] < 0:
                dist[nr][nc] = dist[r][c] + 1
                queue.append((nr, nc))
    found.sort(key=lambda t: (t[0], t[1]))
    return [[r, c] for _, _, r, c in found[:k]]
