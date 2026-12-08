def num_rabbits(answers):
    counts = {}
    for a in answers:
        counts[a] = counts.get(a, 0) + 1
    total = 0
    for a, c in counts.items():
        size = a + 1
        groups = (c + size - 1) // size
        total += groups * size
    return total
