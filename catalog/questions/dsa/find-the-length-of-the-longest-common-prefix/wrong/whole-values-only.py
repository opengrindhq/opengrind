def longest_common_prefix(arr1, arr2):
    # Wrong on purpose: only the whole arr2 numbers are checked against the prefixes of arr1.
    prefixes = set()
    for x in arr1:
        while x > 0:
            prefixes.add(x)
            x //= 10

    best = 0
    for y in arr2:
        if y in prefixes:
            best = max(best, len(str(y)))
    return best
