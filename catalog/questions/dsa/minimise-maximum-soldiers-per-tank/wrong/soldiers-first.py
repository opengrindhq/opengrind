def min_max_ratio(soldiers: list[int], tanks: int) -> float:
    # Wrong on purpose: each spare tank goes to the battalion with the most soldiers, ignoring tanks already sent.
    n = len(soldiers)
    spares = tanks - n
    sent = [1] * n
    ratios = [float(s) for s in soldiers]
    worst = max(ratios)
    for spare in range(1, spares + 1):
        battalion = soldiers.index(max(soldiers))
        sent[battalion] += 1
        ratios[battalion] = soldiers[battalion] / sent[battalion]
        worst = max(ratios)
        waiting = ratios.index(worst)  # the battalion that needs the next tank
    return worst
