def find_least_num_of_unique_ints(arr, k):
    # Wrong on purpose: every removal is assumed to wipe out one whole distinct value.
    return max(0, len(set(arr)) - k)
