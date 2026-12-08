def peak(arr):
    i = 0
    while arr.get(i) < arr.get(i + 1):
        i += 1
    return i
