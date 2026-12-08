def divide_players(skill):
    # Wrong on purpose: pairs neighbours in sorted order instead of the two ends.
    skill = sorted(skill)
    totals = set()
    total = 0
    for i in range(0, len(skill), 2):
        a, b = skill[i], skill[i + 1]
        totals.add(a + b)
        total += a * b
    return total if len(totals) == 1 else -1
