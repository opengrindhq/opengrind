def find_special_integer(arr):
    # Wrong on purpose: tests blocks of exactly a quarter, not more than a quarter.
    size = max(1, len(arr) // 4)
    for i in range(len(arr) - size + 1):
        last = i + size - 1
        if arr[i] == arr[last]:
            return arr[i]
