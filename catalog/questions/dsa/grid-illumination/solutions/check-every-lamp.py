def grid_illumination(n, lamps, queries):
    active = set((r, c) for r, c in lamps)
    answer = []
    for r, c in queries:
        lit = any(lr == r or lc == c or lr - lc == r - c or lr + lc == r + c for lr, lc in active)
        answer.append(1 if lit else 0)
        active = {(lr, lc) for lr, lc in active if abs(lr - r) > 1 or abs(lc - c) > 1}
    return answer
