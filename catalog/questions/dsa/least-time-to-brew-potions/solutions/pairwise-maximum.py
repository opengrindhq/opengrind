def min_time(skill: list[int], mana: list[int]) -> int:
    n = len(skill)
    prefix = [0] * (n + 1)
    for i, s in enumerate(skill):
        prefix[i + 1] = prefix[i] + s
    total = 0
    for j in range(len(mana) - 1):
        a, b = mana[j], mana[j + 1]
        # When each wizard works on this potion and on the next, each counted from that potion's own start.
        now = [(a * prefix[i], a * prefix[i + 1]) for i in range(n)]
        then = [(b * prefix[i], b * prefix[i + 1]) for i in range(n)]
        gap = 0
        for i in range(n):
            leaves = now[i][1]
            arrives = then[i][0]
            need = leaves - arrives
            gap = max(gap, need)
        total += gap
    return total + prefix[n] * mana[-1]
