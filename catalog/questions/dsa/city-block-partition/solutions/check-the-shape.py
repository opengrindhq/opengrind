def critical_blocks(top: str, bottom: str) -> int:
    rows = (top, bottom)
    count = 0
    for c in range(1, len(top) - 1):
        for r in range(2):
            own = rows[r][c - 1:c + 2]  # the block and its two side neighbours
            facing = rows[1 - r][c - 1:c + 2]  # the three blocks across from them
            if own == '...' and facing == 'x.x':
                count += 1
    return count
