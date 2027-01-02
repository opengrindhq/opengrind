def least_greater_element(arr: list[int]) -> list[int]:
    n = len(arr)
    result = [-1] * n
    for i in range(n - 1):
        for j in range(i + 1, n):
            later = arr[j]
            if later > arr[i] and (result[i] == -1 or later < result[i]):
                result[i] = later
    return result
