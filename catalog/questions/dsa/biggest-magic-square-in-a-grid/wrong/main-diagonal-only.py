def largest_magic_square(grid: list[list[int]]) -> int:
    # Wrong on purpose: checks rows, columns and the main diagonal, and forgets the other diagonal.
    m, n = len(grid), len(grid[0])
    best = 1
    for k in range(2, min(m, n) + 1):
        for i in range(m - k + 1):
            for j in range(n - k + 1):
                block = [row[j:j + k] for row in grid[i:i + k]]
                target = sum(block[0])
                if not all(sum(r) == target for r in block):
                    continue
                if not all(sum(block[t][c] for t in range(k)) == target for c in range(k)):
                    continue
                if sum(block[t][t] for t in range(k)) == target:
                    best = k
    return best
