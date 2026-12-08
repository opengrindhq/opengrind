def k_items_with_maximum_sum(num_ones: int, num_zeros: int, num_neg_ones: int, k: int) -> int:
    # Wrong on purpose: ignores the zeros, so -1s are taken as soon as the 1s run out.
    ones_taken = min(k, num_ones)
    neg_taken = max(0, k - num_ones)
    return ones_taken - neg_taken
