def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    passes = [c[0] for c in classes]
    totals = [c[1] for c in classes]
    for _ in range(extra_students):
        best = min(range(len(classes)), key=lambda i: passes[i] / totals[i])
        passes[best] += 1
        totals[best] += 1
    return sum(passes[i] / totals[i] for i in range(len(classes))) / len(classes)
