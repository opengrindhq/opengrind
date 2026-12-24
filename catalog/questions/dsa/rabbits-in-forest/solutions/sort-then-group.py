def num_rabbits(answers):
    ordered = sorted(answers)
    total = 0
    i = 0
    while i < len(ordered):
        a = ordered[i]
        j = i
        while j < len(ordered) and ordered[j] == a:
            j += 1
        size = a + 1  # the rabbit itself and its a others
        count = j - i
        groups = (count + size - 1) // size  # rounded up
        rabbits = groups * size
        total += rabbits
        i = j
    return total
