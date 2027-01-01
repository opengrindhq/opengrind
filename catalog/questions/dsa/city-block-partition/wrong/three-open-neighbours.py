# Wrong on purpose: three open neighbours are taken for three separate groups, though a ring may still join two of them.
def critical_blocks(top: str, bottom: str) -> int:
    n = len(top)
    rows = (top, bottom)
    count = 0
    for r in range(2):
        for c in range(1, n - 1):
            if rows[r][c - 1:c + 2] == '...' and rows[1 - r][c:c + 1] == '.':
                count += 1
    return count
