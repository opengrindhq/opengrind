def longest_common_prefix(arr1, arr2):
    # Wrong on purpose: one-digit prefixes never go into the set.
    prefixes = set()
    for x in arr1:
        prefix = x
        while prefix >= 10:
            prefixes.add(prefix)
            prefix //= 10

    best = 0
    for y in arr2:
        prefix = y
        for length in range(len(str(y)), best, -1):
            if prefix in prefixes:
                best = length
                break
            prefix //= 10
    return best
