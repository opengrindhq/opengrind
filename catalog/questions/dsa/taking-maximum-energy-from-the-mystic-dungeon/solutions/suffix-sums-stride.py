def maximum_energy(energy, k):
    totals = list(energy)
    for i in range(len(energy) - k - 1, -1, -1):
        gain = energy[i]
        ahead = i + k
        rest = totals[ahead]
        totals[i] = gain + rest
    return max(totals)
