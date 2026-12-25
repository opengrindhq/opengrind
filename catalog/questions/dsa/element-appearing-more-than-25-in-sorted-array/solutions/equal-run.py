def find_special_integer(arr):
    # The answer has more than a quarter of the places, so its run fills at least this many side by side.
    size = len(arr) // 4 + 1
    for i in range(len(arr) - size + 1):
        last = i + size - 1
        if arr[i] == arr[last]:
            return arr[i]
