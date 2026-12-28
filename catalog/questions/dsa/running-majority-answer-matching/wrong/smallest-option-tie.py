def instant_scores(sheets: list[list[int]]) -> list[int]:
    # Wrong on purpose: a tie goes to the smaller option, not the most recent choice.
    n = len(sheets[0])
    counts = [[0] * 5 for _ in range(n)]
    best = [0] * n
    result = []
    for row in sheets:
        for q, a in enumerate(row):
            if a == 0:
                continue
            counts[q][a] += 1
            top = 0
            for o in range(1, 5):
                if counts[q][o] and (top == 0 or counts[q][o] > counts[q][top]):
                    top = o
            best[q] = top
        score = sum(1 for q, a in enumerate(row) if a and a == best[q])
        result.append(score)
    return result
