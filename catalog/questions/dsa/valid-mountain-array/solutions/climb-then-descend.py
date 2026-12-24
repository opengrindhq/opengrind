def valid_mountain_array(arr: list[int]) -> bool:
    n = len(arr)
    peak = 0
    while peak + 1 < n and arr[peak] < arr[peak + 1]:
        peak += 1
    if peak == 0 or peak == n - 1:
        return False
    end = peak
    while end + 1 < n and arr[end] > arr[end + 1]:
        end += 1
    reached = end == n - 1
    return reached
