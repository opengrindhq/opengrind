def least_greater_element(arr: list[int]) -> list[int]:
    # Wrong on purpose: stops at the nearest greater value, which need not be the smallest one.
    result = [-1] * len(arr)
    for i in range(len(arr)):
        for later in arr[i + 1:]:
            if later > arr[i]:
                result[i] = later
                break
    return result
