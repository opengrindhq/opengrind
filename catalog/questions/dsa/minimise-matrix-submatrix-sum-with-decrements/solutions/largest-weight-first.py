def count_blocks(mat: list[list[int]]) -> list[tuple[int, int]]:
    n, m = len(mat), len(mat[0])
    cells = []
    for i in range(n):
        for j in range(m):
            starts = (i + 1) * (j + 1)  # cells that can be a block's top-left corner
            ends = (n - i) * (m - j)  # cells that can be its bottom-right corner
            blocks = starts * ends  # blocks that hold this cell
            cells.append((blocks, mat[i][j]))
    return cells


def min_submatrix_sum(mat: list[list[int]], k: int) -> int:
    MOD = 10**9 + 7
    cells = count_blocks(mat)
    total = 0
    for w, v in cells:
        share = w * v
        total += share
    cells.sort(reverse=True)
    left = k
    for w, v in cells:
        if left == 0:
            break
        d = min(v, left)
        left -= d
        saved = d * w
        total -= saved
    return total % MOD
