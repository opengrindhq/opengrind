def max_energy_boost(energy_drink_a, energy_drink_b):
    n = len(energy_drink_a)
    # ends_a[i]: the most energy after hour i when hour i was drink A; ends_b[i] the same for drink B.
    ends_a = [0] * n
    ends_b = [0] * n
    for i in range(n):
        stay_a = ends_a[i - 1] if i >= 1 else 0
        switch_a = ends_b[i - 2] if i >= 2 else 0
        ends_a[i] = energy_drink_a[i] + max(stay_a, switch_a)
        stay_b = ends_b[i - 1] if i >= 1 else 0
        switch_b = ends_a[i - 2] if i >= 2 else 0
        ends_b[i] = energy_drink_b[i] + max(stay_b, switch_b)
    return max(ends_a[n - 1], ends_b[n - 1])
