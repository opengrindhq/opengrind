def contains_pattern(arr, m, k):
    for start in range(len(arr) - m * k + 1):
        if all(arr[start + j] == arr[start + j % m] for j in range(m * k)):
            return True
    return False
