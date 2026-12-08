def num_times_all_blue(flips):
    row = [0] * (len(flips) + 1)
    count = 0
    for step, position in enumerate(flips, 1):
        row[position] = 1
        lined_up = True
        for bit in range(1, step + 1):
            if row[bit] == 0:
                lined_up = False
                break
        if lined_up:
            count += 1
    return count
