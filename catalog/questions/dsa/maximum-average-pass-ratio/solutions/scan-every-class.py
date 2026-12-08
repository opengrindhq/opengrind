def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    passes = [c[0] for c in classes]
    totals = [c[1] for c in classes]
    for _ in range(extra_students):
        best, best_gain = 0, -1.0
        for i in range(len(classes)):
            p, t = passes[i], totals[i]
            gain = (p + 1) / (t + 1) - p / t
            if gain > best_gain:
                best, best_gain = i, gain
        passes[best] += 1
        totals[best] += 1
    return sum(passes[i] / totals[i] for i in range(len(classes))) / len(classes)
