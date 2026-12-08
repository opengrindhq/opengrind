import heapq


def swim_in_water(grid: list[list[int]]) -> int:
    n = len(grid)
    done = set()
    heap = [(grid[0][0], 0, 0)]
    while heap:
        time, r, c = heapq.heappop(heap)
        if (r, c) in done:
            continue
        done.add((r, c))
        if (r, c) == (n - 1, n - 1):
            return time
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and (nr, nc) not in done:
                heapq.heappush(heap, (max(time, grid[nr][nc]), nr, nc))
    return -1
