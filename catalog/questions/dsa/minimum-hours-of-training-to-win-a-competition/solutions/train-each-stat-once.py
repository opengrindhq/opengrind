def min_number_of_hours(initial_energy: int, initial_experience: int, energy: list[int], experience: list[int]) -> int:
    # Energy and experience never affect each other, so each one is trained on its own.
    # Winning every fight leaves at least 1 energy, so the start must cover the total cost plus one.
    energy_hours = max(0, sum(energy) + 1 - initial_energy)
    needed = 0
    gained = 0
    for x in experience:
        # Before this fight the experience must be more than x, and the earlier wins have added `gained`.
        needed = max(needed, x - gained + 1)
        gained += x
    experience_hours = max(0, needed - initial_experience)
    return energy_hours + experience_hours
