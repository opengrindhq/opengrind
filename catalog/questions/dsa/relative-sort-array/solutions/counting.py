def relative_sort_array(arr1, arr2):
    count = [0] * 1001
    for v in arr1:
        count[v] += 1
    result = []
    for v in arr2:
        result.extend([v] * count[v])
        count[v] = 0
    for v in range(1001):
        result.extend([v] * count[v])
    return result
