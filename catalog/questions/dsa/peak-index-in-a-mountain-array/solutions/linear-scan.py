def peak_index_in_mountain_array(arr: list[int]) -> int:
    for i in range(len(arr) - 1):
        value, after = arr[i], arr[i + 1]
        if value > after:  # the first fall: the list climbed all the way to here
            return i
    return len(arr) - 1  # never reached on a mountain
