def num_pairs_divisible_by60(time):
    counts = [0] * 60
    total = 0
    for t in time:
        r = t % 60
        total += counts[(60 - r) % 60]
        counts[r] += 1
    return total
