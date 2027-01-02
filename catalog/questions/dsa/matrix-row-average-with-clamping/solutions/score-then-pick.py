def fittest_rows(oxygen: list[list[int]]) -> list[int]:
    # First pass: one score for each row.
    scores = []
    for row in oxygen:
        counted = [v if 1 <= v <= 100 else 0 for v in row]
        total = sum(counted)
        whole, left = total // 3, total % 3
        score = whole + 1 if left == 2 else whole  # 2 left over is past the half
        scores.append(score)
    best = max(scores)
    if best < 70:
        return []
    # Second pass: every row that has the best score.
    rows = []
    for i in range(len(scores)):
        if scores[i] == best:
            rows.append(i)
    return rows
