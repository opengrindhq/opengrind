def find_pattern(matrix: list[list[int]], pattern: list[str]) -> list[int]:
    # Wrong on purpose: only letter-to-digit is checked, so two letters can share a digit.
    rows, cols = len(matrix), len(matrix[0])
    pr, pc = len(pattern), len(pattern[0])
    for top in range(rows - pr + 1):
        for left in range(cols - pc + 1):
            letter_to_digit = {}
            ok = True
            for i in range(pr):
                for j in range(pc):
                    ch = pattern[i][j]
                    d = matrix[top + i][left + j]
                    if ch.isdigit():
                        ok = int(ch) == d
                    elif ch in letter_to_digit:
                        ok = letter_to_digit[ch] == d
                    else:
                        letter_to_digit[ch] = d
                    if not ok:
                        break
                if not ok:
                    break
            if ok:
                return [top, left]
    return [-1, -1]
