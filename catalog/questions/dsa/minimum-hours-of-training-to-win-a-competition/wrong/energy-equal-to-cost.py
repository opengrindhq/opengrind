def min_number_of_hours(initial_energy: int, initial_experience: int, energy: list[int], experience: list[int]) -> int:
    # Wrong on purpose: energy only has to match the total cost, not stay above it.
    energy_hours = max(0, sum(energy) - initial_energy)
    needed = 0
    gained = 0
    for x in experience:
        needed = max(needed, x - gained + 1)
        gained += x
    experience_hours = max(0, needed - initial_experience)
    return energy_hours + experience_hours
