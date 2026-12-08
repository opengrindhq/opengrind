def peak_index_in_mountain_array(arr: list[int]) -> int:
    # The first place where the list falls is the peak.
    for i in range(len(arr) - 1):
        if arr[i] > arr[i + 1]:
            return i
    return len(arr) - 1
