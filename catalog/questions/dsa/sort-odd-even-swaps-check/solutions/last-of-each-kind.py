def can_sort_by_parity_swaps(arr):
    last = [-1, -1]  # the last even value and the last odd value read; -1 is none yet
    for x in arr:
        parity = x % 2
        before = last[parity]
        if x < before:
            return 0
        last[parity] = x
    return 1
