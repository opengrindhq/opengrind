def k_items_with_maximum_sum(num_ones: int, num_zeros: int, num_neg_ones: int, k: int) -> int:
    ones_taken = min(k, num_ones)
    neg_taken = max(0, k - num_ones - num_zeros)
    return ones_taken - neg_taken
