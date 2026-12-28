def sort_two_runs(arr):
    n = len(arr)
    # The order drops at most once, and that drop is where the second run starts.
    split = n
    for at in range(1, n):
        previous = arr[at - 1]
        if arr[at] < previous:
            split = at
            break
    # Copy both runs before writing: from here on, arr is overwritten from the front.
    first = arr[:split]
    second = arr[split:]
    i = j = k = 0
    while i < len(first) and j < len(second):
        if first[i] <= second[j]:
            arr[k] = first[i]
            i += 1
        else:
            arr[k] = second[j]
            j += 1
        k += 1
    while i < len(first):
        arr[k] = first[i]
        i += 1
        k += 1
    while j < len(second):
        arr[k] = second[j]
        j += 1
        k += 1
