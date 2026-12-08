def peak_index_in_mountain_array(arr: list[int]) -> int:
    n = len(arr)
    for i in range(n):
        rising = all(arr[j] < arr[j + 1] for j in range(i))
        falling = all(arr[j] > arr[j + 1] for j in range(i, n - 1))
        if rising and falling:
            return i
    return -1
