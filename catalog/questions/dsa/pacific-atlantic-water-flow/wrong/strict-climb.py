def pacific_atlantic(heights: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the flood climbs only into strictly higher neighbours, so flat stretches block it.
    rows, cols = len(heights), len(heights[0])

    def climb(starts: list[tuple[int, int]]) -> set[tuple[int, int]]:
        reached = set(starts)
        stack = list(starts)
        while stack:
            x, y = stack.pop()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if (
                    0 <= nx < rows
                    and 0 <= ny < cols
                    and (nx, ny) not in reached
                    and heights[nx][ny] > heights[x][y]
                ):
                    reached.add((nx, ny))
                    stack.append((nx, ny))
        return reached

    pacific = [(0, c) for c in range(cols)] + [(r, 0) for r in range(1, rows)]
    atlantic = [(rows - 1, c) for c in range(cols)] + [(r, cols - 1) for r in range(rows - 1)]
    both = climb(pacific) & climb(atlantic)
    return [[r, c] for r, c in sorted(both)]
