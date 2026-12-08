def longest_common_prefix(arr1, arr2):
    # Wrong on purpose: returns as soon as one pair shares a leading digit.
    for x in arr1:
        for y in arr2:
            a, b = str(x), str(y)
            length = 0
            while length < min(len(a), len(b)) and a[length] == b[length]:
                length += 1
            if length > 0:
                return length
    return 0
