def sort_two_runs(arr):
    # Wrong on purpose: writes into arr while the first run is still being read from it.
    n = len(arr)
    split = n
    for at in range(1, n):
        if arr[at] < arr[at - 1]:
            split = at
            break
    i, j, k = 0, split, 0
    while i < split and j < n:
        if arr[i] <= arr[j]:
            arr[k] = arr[i]
            i += 1
        else:
            arr[k] = arr[j]
            j += 1
        k += 1
    while i < split:
        arr[k] = arr[i]
        i += 1
        k += 1
