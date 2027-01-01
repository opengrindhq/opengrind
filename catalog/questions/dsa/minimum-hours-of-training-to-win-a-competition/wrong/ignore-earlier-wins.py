def min_number_of_hours(initial_energy: int, initial_experience: int, energy: list[int], experience: list[int]) -> int:
    # Wrong on purpose: trains past the strongest opponent and forgets what the earlier wins add.
    energy_hours = max(0, sum(energy) + 1 - initial_energy)
    experience_hours = max(0, max(experience) + 1 - initial_experience)
    return energy_hours + experience_hours
