def min_time(skill: list[int], mana: list[int]) -> int:
    n = len(skill)
    prefix = [0] * (n + 1)
    for i, s in enumerate(skill):
        prefix[i + 1] = prefix[i] + s
    total = 0
    for j in range(len(mana) - 1):
        a, b = mana[j], mana[j + 1]
        total += max(a * prefix[i + 1] - b * prefix[i] for i in range(n))
    return total + prefix[n] * mana[-1]
