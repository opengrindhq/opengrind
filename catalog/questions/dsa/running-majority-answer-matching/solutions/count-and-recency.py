def instant_scores(sheets: list[list[int]]) -> list[int]:
    n = len(sheets[0])
    counts = [[0] * 5 for _ in range(n)]
    last = [[-1] * 5 for _ in range(n)]
    best = [0] * n
    result = []
    for p, row in enumerate(sheets):
        for q, a in enumerate(row):
            if a == 0:
                continue
            counts[q][a] += 1
            last[q][a] = p
            top = 0
            for o in range(1, 5):
                if counts[q][o] and (top == 0 or (counts[q][o], last[q][o]) > (counts[q][top], last[q][top])):
                    top = o
            best[q] = top
        score = sum(1 for q, a in enumerate(row) if a and a == best[q])
        result.append(score)
    return result
