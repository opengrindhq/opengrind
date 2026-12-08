def maximum_energy(energy, k):
    best = None
    for start in range(len(energy)):
        total = 0
        for pos in range(start, len(energy), k):
            total += energy[pos]
        if best is None or total > best:
            best = total
    return best
