def divide_players(skill):
    skill = sorted(skill)
    n = len(skill)
    target = skill[0] + skill[-1]
    total = 0
    for i in range(n // 2):
        a, b = skill[i], skill[n - 1 - i]
        if a + b != target:
            return -1
        total += a * b
    return total
