def longest_common_prefix(arr1, arr2):
    best = 0
    for x in arr1:
        for y in arr2:
            a, b = str(x), str(y)
            length = 0
            while length < min(len(a), len(b)) and a[length] == b[length]:
                length += 1
            best = max(best, length)
    return best
