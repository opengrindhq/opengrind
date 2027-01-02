def find_pattern(matrix: list[list[int]], pattern: list[str]) -> list[int]:
    rows, cols = len(matrix), len(matrix[0])
    pr, pc = len(pattern), len(pattern[0])
    for top in range(rows - pr + 1):
        for left in range(cols - pc + 1):
            ok = True
            # Number the block's cells from 0, row by row.
            for cell in range(pr * pc):
                i, j = cell // pc, cell % pc
                ch, d = pattern[i][j], matrix[top + i][left + j]
                if ch.isdigit():
                    ok = int(ch) == d
                else:
                    for earlier in range(cell):
                        i2, j2 = earlier // pc, earlier % pc
                        ch2, d2 = pattern[i2][j2], matrix[top + i2][left + j2]
                        # Same letter must mean same digit, and the other way round.
                        if not ch2.isdigit() and (ch == ch2) != (d == d2):
                            ok = False
                            break
                if not ok:
                    break
            if ok:
                return [top, left]
    return [-1, -1]
