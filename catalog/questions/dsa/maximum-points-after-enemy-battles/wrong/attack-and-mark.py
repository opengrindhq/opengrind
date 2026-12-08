def maximum_points(enemy_energies, current_energy):
    return sum(1 for energy in enemy_energies if energy <= current_energy)
