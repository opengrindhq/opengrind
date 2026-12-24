def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    n = len(classes)
    passes = [c[0] for c in classes]
    totals = [c[1] for c in classes]
    ratios = [passes[i] / totals[i] for i in range(n)]
    for _ in range(extra_students):
        # What each class's ratio would be with this student in it.
        raised = [(passes[i] + 1) / (totals[i] + 1) for i in range(n)]
        best = 0  # the class whose ratio would rise the most
        for i in range(1, n):
            if raised[i] - ratios[i] > raised[best] - ratios[best]:
                best = i
        passes[best] += 1
        totals[best] += 1
        ratios[best] = raised[best]
    average = sum(ratios) / n
    return average
