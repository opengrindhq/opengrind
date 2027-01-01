def min_number_of_hours(initial_energy: int, initial_experience: int, energy: list[int], experience: list[int]) -> int:
    start_energy = initial_energy
    start_experience = initial_experience
    hours = 0
    while True:
        have_energy = start_energy
        have_experience = start_experience
        lost = False
        for i in range(len(energy)):
            if have_energy <= energy[i]:
                start_energy += 1  # lost on energy: one hour on energy, then start over
                lost = True
                break
            if have_experience <= experience[i]:
                start_experience += 1  # lost on experience: one hour on experience, then start over
                lost = True
                break
            have_energy -= energy[i]
            have_experience += experience[i]
        if not lost:
            return hours
        hours += 1
