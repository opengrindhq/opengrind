def num_rabbits(answers):
    # Wrong on purpose: counts only the full groups, so a partly filled group is dropped.
    counts = {}
    for a in answers:
        counts[a] = counts.get(a, 0) + 1
    total = 0
    for a, c in counts.items():
        total += (c // (a + 1)) * (a + 1)
    return total
