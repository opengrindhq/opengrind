from collections import Counter


def grid_illumination(n, lamps, queries):
    lit = set()
    rows, cols, diagonals, anti = Counter(), Counter(), Counter(), Counter()
    for lamp_r, lamp_c in lamps:
        if (lamp_r, lamp_c) not in lit:  # a lamp listed twice is still one lamp
            lit.add((lamp_r, lamp_c))
            rows[lamp_r] += 1
            cols[lamp_c] += 1
            diagonals[lamp_r - lamp_c] += 1
            anti[lamp_r + lamp_c] += 1
    answer = []
    for r, c in queries:
        diagonal, anti_diagonal = r - c, r + c
        in_row, in_col = rows[r], cols[c]  # lamps on, for each line through the cell
        in_diagonal, in_anti = diagonals[diagonal], anti[anti_diagonal]
        illuminated = in_row > 0 or in_col > 0 or in_diagonal > 0 or in_anti > 0
        answer.append(1 if illuminated else 0)
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                cell = (r + dr, c + dc)
                if cell in lit:
                    lit.remove(cell)
                    lamp_r, lamp_c = cell
                    rows[lamp_r] -= 1
                    cols[lamp_c] -= 1
                    diagonals[lamp_r - lamp_c] -= 1
                    anti[lamp_r + lamp_c] -= 1
    return answer
