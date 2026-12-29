def min_max_ratio(soldiers: list[int], tanks: int) -> float:
    n = len(soldiers)
    spares = tanks - n
    sent = [1] * n  # tanks each battalion has
    ratios = [float(s) for s in soldiers]  # soldiers per tank in each battalion
    worst = max(ratios)
    for spare in range(1, spares + 1):
        # Only a tank for the battalion with the largest ratio can bring the largest ratio down.
        battalion = ratios.index(worst)
        sent[battalion] += 1
        ratios[battalion] = soldiers[battalion] / sent[battalion]
        worst = max(ratios)
    return worst
