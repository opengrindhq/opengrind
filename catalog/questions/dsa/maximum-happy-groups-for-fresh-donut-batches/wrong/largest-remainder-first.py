def max_happy_groups(batch_size, groups):
    # Wrong on purpose: the groups with the biggest leftover go first, since they seem hardest to fit.
    b = batch_size
    order = sorted(groups, key=lambda g: -(g % b))
    served = 0
    happy = 0
    for g in order:
        if served % b == 0:
            happy += 1
        served += g
    return happy
