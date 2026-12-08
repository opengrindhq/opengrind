def divide_players(skill):
    # Wrong on purpose: pairs the ends but never reports a failed split.
    skill = sorted(skill)
    total = 0
    for i in range(len(skill) // 2):
        total += skill[i] * skill[-1 - i]
    return total
