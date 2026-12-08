def num_rabbits(answers):
    ordered = sorted(answers)
    total = 0
    i = 0
    while i < len(ordered):
        j = i
        while j < len(ordered) and ordered[j] == ordered[i]:
            j += 1
        size = ordered[i] + 1
        count = j - i
        total += (count + size - 1) // size * size
        i = j
    return total
