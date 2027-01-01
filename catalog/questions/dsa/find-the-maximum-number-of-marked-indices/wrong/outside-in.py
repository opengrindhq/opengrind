def max_num_of_marked_indices(nums: list[int]) -> int:
    values = sorted(nums)
    lo, hi = 0, len(values) - 1
    pairs = 0
    while lo < hi:
        smallest = values[lo]
        largest = values[hi]
        need = 2 * smallest
        if need <= largest:
            pairs += 1
            lo += 1
        hi -= 1
    return 2 * pairs
