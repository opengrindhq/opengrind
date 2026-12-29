def largest_magic_square(grid: list[list[int]]) -> int:
    # Wrong on purpose: grows the side and stops at the first side with no magic block.
    m, n = len(grid), len(grid[0])
    best = 1
    for side in range(2, min(m, n) + 1):
        found = False
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                block = [row[left:left + side] for row in grid[top:top + side]]
                lines = [sum(row) for row in block] + [sum(col) for col in zip(*block)]
                lines.append(sum(block[t][t] for t in range(side)))
                lines.append(sum(block[t][side - 1 - t] for t in range(side)))
                if len(set(lines)) == 1:
                    found = True
        if not found:
            return best
        best = side
    return best
