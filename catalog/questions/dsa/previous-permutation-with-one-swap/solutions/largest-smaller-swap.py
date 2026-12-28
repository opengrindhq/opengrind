def prev_perm_opt1(arr: list[int]) -> list[int]:
    last = len(arr) - 1
    tail = last  # from tail to the end, the values never fall
    i = tail - 1
    while i >= 0 and arr[i] <= arr[tail]:
        tail = i
        i -= 1
    if i < 0:
        return list(arr)  # no value has a smaller one after it
    # The tail is in order, so the first value below arr[i] from the right is the largest one below it.
    j = last
    while arr[j] >= arr[i]:
        j -= 1
    lower = arr[j]
    # Take the leftmost copy: it puts the bigger value further forward.
    while j > tail and arr[j - 1] == lower:
        j -= 1
    result = list(arr)
    result[i], result[j] = arr[j], arr[i]
    return result
