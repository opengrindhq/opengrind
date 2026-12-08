def maximum_energy(energy, k):
    totals = list(energy)
    for i in range(len(energy) - k - 1, -1, -1):
        totals[i] += totals[i + k]
    return max(totals)
