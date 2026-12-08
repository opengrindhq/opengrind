def journey_energy(energy: list[int], wind: list[int], start_energy: int) -> int:
    # Wrong on purpose: treats equal energy and cost as stuck.
    e = start_energy
    for i in range(len(energy) - 1):
        if wind[i] > 0:
            cost = 0
        elif wind[i] < 0:
            cost = 1 - wind[i]
        else:
            cost = 1
        if e <= cost:
            return -1
        e = e - cost + energy[i + 1]
    return e
