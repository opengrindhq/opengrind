def get_maximum_gold(grid: list[list[int]]) -> int:
    # Wrong on purpose: always steps to the neighbour with the most gold, never weighing what comes after.
    rows, cols = len(grid), len(grid[0])
    answer = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 0:
                continue
            seen = {(r, c)}
            total = grid[r][c]
            cur = (r, c)
            while True:
                options = [
                    (nr, nc)
                    for nr, nc in ((cur[0] + 1, cur[1]), (cur[0] - 1, cur[1]), (cur[0], cur[1] + 1), (cur[0], cur[1] - 1))
                    if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] > 0 and (nr, nc) not in seen
                ]
                if not options:
                    break
                cur = max(options, key=lambda p: grid[p[0]][p[1]])
                seen.add(cur)
                total += grid[cur[0]][cur[1]]
            answer = max(answer, total)
    return answer
