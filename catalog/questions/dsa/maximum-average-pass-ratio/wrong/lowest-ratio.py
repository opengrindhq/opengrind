def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    passes = [c[0] for c in classes]
    totals = [c[1] for c in classes]
    ratios = [passes[i] / totals[i] for i in range(len(classes))]
    for _ in range(extra_students):
        lowest = ratios.index(min(ratios))
        passes[lowest] += 1
        totals[lowest] += 1
        ratios[lowest] = passes[lowest] / totals[lowest]
    return sum(ratios) / len(ratios)
