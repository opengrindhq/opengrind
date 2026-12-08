def min_subset_difference(arr: list[int]) -> int:
    # Wrong on purpose: only checks the parity of the total.
    return 0 if sum(arr) % 2 == 0 else 1
