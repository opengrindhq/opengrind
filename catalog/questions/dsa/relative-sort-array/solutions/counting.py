def count_values(arr1):
    largest = max(arr1)
    count = [0] * (largest + 1)  # one counter for each value from 0 to the largest
    for v in arr1:
        count[v] += 1
    return count


def relative_sort_array(arr1, arr2):
    left = count_values(arr1)  # left[v]: copies of v that the walk along arr2 has not written
    result = []
    for v in arr2:
        copies = left[v]
        result.extend([v] * copies)
        left[v] = 0  # written, so the last walk passes over it
    for v in range(len(left)):
        copies = left[v]  # 0 for a value arr2 used up or arr1 never had
        result.extend([v] * copies)
    return result
