def min_subset_for_max_or(arr: list[int]) -> int:
    # Wrong on purpose: keep each element that adds a new bit to the running OR, in array order.
    current = 0
    count = 0
    for v in arr:
        if v | current != current:
            current |= v
            count += 1
    return count
