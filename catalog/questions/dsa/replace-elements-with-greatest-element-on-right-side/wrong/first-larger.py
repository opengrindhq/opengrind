def replace_elements(arr):
    # Wrong on purpose: each position takes the first larger value to its right, not the largest.
    result = []
    for i in range(len(arr)):
        found = -1
        for j in range(i + 1, len(arr)):
            if arr[j] > arr[i]:
                found = arr[j]
                break
        result.append(found)
    return result
