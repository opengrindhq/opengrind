def valid_mountain_array(arr: list[int]) -> bool:
    # Wrong on purpose: accepts equal neighbours on either slope.
    n = len(arr)
    if n < 3:
        return False
    i = 0
    while i + 1 < n and arr[i] <= arr[i + 1]:
        before = arr[i]
        i += 1
    if i == 0 or i == n - 1:
        return False
    while i + 1 < n and arr[i] >= arr[i + 1]:
        before = arr[i]
        i += 1
    return i == n - 1
