def can_sort_by_parity_swaps(arr):
    # Wrong on purpose: only neighbouring pairs are checked, so values two places apart are never compared.
    for i in range(len(arr) - 1):
        left, right = arr[i], arr[i + 1]
        if left > right and (left - right) % 2 == 0:
            return 0
    return 1
