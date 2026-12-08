def can_be_equal(target, arr):
    # Wrong on purpose: compares which values appear, not how many times.
    return set(target) == set(arr)
