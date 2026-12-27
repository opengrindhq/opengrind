def grid_illumination(n, lamps, queries):
    active = {(r, c) for r, c in lamps}  # a set, so a lamp listed twice is one lamp
    answer = []
    for r, c in queries:
        lit = 0
        for lr, lc in active:
            if lr == r or lc == c or lr - lc == r - c or lr + lc == r + c:
                lit = 1
                break
        answer.append(lit)
        # Keep only the lamps more than one step away from the query cell.
        active = {lamp for lamp in active if abs(lamp[0] - r) > 1 or abs(lamp[1] - c) > 1}
    return answer
