# Wrong on purpose: only songs with the same leftover are counted as pairs.
def num_pairs_divisible_by60(time):
    seen = {}
    total = 0
    for t in time:
        r = t % 60
        total += seen.get(r, 0)
        seen[r] = seen.get(r, 0) + 1
    return total
