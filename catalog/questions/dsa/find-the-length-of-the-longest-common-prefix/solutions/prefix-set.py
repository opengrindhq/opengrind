def longest_common_prefix(arr1, arr2):
    # Every prefix of every number in arr1.
    prefixes = set()
    for x in arr1:
        while x > 0:
            prefixes.add(x)
            x //= 10

    best = 0
    for y in arr2:
        v = y
        for length in range(len(str(y)), best, -1):
            if v in prefixes:
                best = length
                break
            v //= 10
    return best
