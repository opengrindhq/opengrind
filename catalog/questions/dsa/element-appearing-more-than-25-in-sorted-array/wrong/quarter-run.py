def find_special_integer(arr):
    # Wrong on purpose: looks for a run of exactly a quarter, not more than a quarter.
    run = max(1, len(arr) // 4)
    for i in range(len(arr) - run + 1):
        if arr[i] == arr[i + run - 1]:
            return arr[i]
