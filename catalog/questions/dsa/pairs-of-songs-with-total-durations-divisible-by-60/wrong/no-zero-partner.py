# Wrong on purpose: the partner of leftover 0 would be index 60, which never gets a tally.
def num_pairs_divisible_by60(time):
    counts = [0] * 61
    total = 0
    for t in time:
        r = t % 60
        total += counts[60 - r]
        counts[r] += 1
    return total
