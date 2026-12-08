def maximum_points(enemy_energies, current_energy):
    weakest = min(enemy_energies)
    if current_energy < weakest:
        return 0
    total = sum(enemy_energies)
    # The first attack on the weakest enemy is paid for once; all the energy after that buys more attacks on it.
    return (current_energy + total) // weakest - 1
