def can_sort_by_parity_swaps(arr):
    target = sorted(arr)
    for parity in (0, 1):
        kept = [x for x in arr if x % 2 == parity]
        wanted = [x for x in target if x % 2 == parity]
        if kept != wanted:
            return 0
    return 1
