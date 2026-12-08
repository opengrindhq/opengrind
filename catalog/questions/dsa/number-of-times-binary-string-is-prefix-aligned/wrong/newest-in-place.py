def num_times_all_blue(flips):
    count = 0
    for step, position in enumerate(flips, 1):
        if position == step:
            count += 1
    return count
