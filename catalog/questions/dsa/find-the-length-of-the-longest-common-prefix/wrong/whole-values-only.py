def longest_common_prefix(arr1, arr2):
    # Wrong on purpose: only the whole arr2 numbers are looked up in the set.
    prefixes = set()
    for x in arr1:
        prefix = x
        while prefix > 0:
            prefixes.add(prefix)
            prefix //= 10

    best = 0
    for y in arr2:
        if y in prefixes:
            best = max(best, len(str(y)))
    return best
