def num_times_all_blue(flips):
    highest = 0
    count = 0
    for step, position in enumerate(flips, 1):
        highest = max(highest, position)
        # The first `step` bits are all on exactly when the largest position is `step`.
        if highest == step:
            count += 1
    return count
