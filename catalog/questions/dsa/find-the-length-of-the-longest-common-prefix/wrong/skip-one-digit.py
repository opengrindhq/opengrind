def longest_common_prefix(arr1, arr2):
    # Wrong on purpose: one-digit prefixes never go into the set.
    prefixes = set()
    for x in arr1:
        while x >= 10:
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
