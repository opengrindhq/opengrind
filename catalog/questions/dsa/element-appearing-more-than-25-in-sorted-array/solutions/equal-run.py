def find_special_integer(arr):
    # The answer fills more than a quarter, so it fills at least this many places in a row.
    run = len(arr) // 4 + 1
    for i in range(len(arr) - run + 1):
        if arr[i] == arr[i + run - 1]:
            return arr[i]
