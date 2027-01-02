def contains_pattern(arr, m, k):
    length = m * k
    for start in range(len(arr) - length + 1):
        repeats = True
        for j in range(length):
            place = start + j
            want = arr[start + j % m]  # the same spot in the first copy of the block
            if arr[place] != want:
                repeats = False
                break
        if repeats:
            return True
    return False
