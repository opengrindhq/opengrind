from collections import deque


def can_mouse_win(grid: list[str], cat_jump: int, mouse_jump: int) -> bool:
    # Wrong on purpose: a pure race to the food. The other animal is ignored, so the mouse wins
    # whenever it needs no more moves than the cat does.
    rows, cols = len(grid), len(grid[0])

    def fewest_moves(letter, jump):
        start = next((r, c) for r in range(rows) for c in range(cols) if grid[r][c] == letter)
        dist = {start: 0}
        queue = deque([start])
        while queue:
            r, c = queue.popleft()
            if grid[r][c] == "F":
                return dist[(r, c)]
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                for step in range(1, jump + 1):
                    nr, nc = r + dr * step, c + dc * step
                    if not (0 <= nr < rows and 0 <= nc < cols) or grid[nr][nc] == "#":
                        break
                    if (nr, nc) not in dist:
                        dist[(nr, nc)] = dist[(r, c)] + 1
                        queue.append((nr, nc))
        return float("inf")

    mouse = fewest_moves("M", mouse_jump)
    return mouse < float("inf") and mouse <= fewest_moves("C", cat_jump)
