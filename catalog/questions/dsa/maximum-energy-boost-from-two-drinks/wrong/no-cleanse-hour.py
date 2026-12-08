def max_energy_boost(energy_drink_a, energy_drink_b):
    # Forgets the cleanse hour: a switch is allowed in the very next hour.
    a = energy_drink_a[0]
    b = energy_drink_b[0]
    for i in range(1, len(energy_drink_a)):
        best = max(a, b)
        a, b = energy_drink_a[i] + best, energy_drink_b[i] + best
    return max(a, b)
