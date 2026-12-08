from collections import Counter


def grid_illumination(n, lamps, queries):
    lit = set()
    rows, cols, diagonals, anti = Counter(), Counter(), Counter(), Counter()
    for r, c in lamps:
        if (r, c) not in lit:  # a lamp listed twice is still one lamp
            lit.add((r, c))
            rows[r] += 1
            cols[c] += 1
            diagonals[r - c] += 1
            anti[r + c] += 1
    answer = []
    for r, c in queries:
        illuminated = rows[r] > 0 or cols[c] > 0 or diagonals[r - c] > 0 or anti[r + c] > 0
        answer.append(1 if illuminated else 0)
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                cell = (r + dr, c + dc)
                if cell in lit:
                    lit.remove(cell)
                    rows[cell[0]] -= 1
                    cols[cell[1]] -= 1
                    diagonals[cell[0] - cell[1]] -= 1
                    anti[cell[0] + cell[1]] -= 1
    return answer
