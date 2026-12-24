def num_rabbits(answers):
    counts = {}
    for reply in answers:
        times = counts.get(reply, 0) + 1
        counts[reply] = times
    total = 0
    for a, count in counts.items():
        size = a + 1  # the rabbit itself and its a others
        groups = (count + size - 1) // size  # rounded up
        rabbits = groups * size
        total += rabbits
    return total
