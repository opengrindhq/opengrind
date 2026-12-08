def maximum_energy(energy, k):
    totals = list(energy)
    for i in range(len(energy) - k - 1, -1, -1):
        totals[i] += totals[i + k]
    best = 0
    for t in totals:
        best = max(best, t)
    return best
