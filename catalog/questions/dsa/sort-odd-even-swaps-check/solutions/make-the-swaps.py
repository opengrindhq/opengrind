def can_sort_by_parity_swaps(arr):
    arr = list(arr)
    for i in range(1, len(arr)):
        # Walk the value at i left, past every bigger value.
        for j in range(i, 0, -1):
            left, right = arr[j - 1], arr[j]
            if left <= right:
                break
            if left % 2 == right % 2:
                return 0  # out of order, and this pair may never swap
            arr[j - 1], arr[j] = right, left
    return 1
