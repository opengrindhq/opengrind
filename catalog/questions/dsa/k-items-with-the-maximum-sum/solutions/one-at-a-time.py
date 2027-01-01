def k_items_with_maximum_sum(num_ones: int, num_zeros: int, num_neg_ones: int, k: int) -> int:
    ones_taken = zeros_taken = neg_taken = 0
    total = 0
    for _ in range(k):
        # Pick the largest number still in the bag.
        if ones_taken < num_ones:
            number = 1
            ones_taken += 1
        elif zeros_taken < num_zeros:
            number = 0
            zeros_taken += 1
        else:
            number = -1
            neg_taken += 1
        total += number
    return total
