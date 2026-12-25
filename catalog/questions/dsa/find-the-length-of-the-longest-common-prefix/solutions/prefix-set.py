def longest_common_prefix(arr1, arr2):
    # Store the prefixes of each arr1 number, longest first.
    prefixes = set()
    for x in arr1:
        prefix = x
        while prefix > 0:
            prefixes.add(prefix)
            prefix //= 10

    # Look up the prefixes of each arr2 number, longest first, while they can still beat best.
    best = 0
    for y in arr2:
        prefix = y
        for length in range(len(str(y)), best, -1):
            if prefix in prefixes:
                best = length
                break
            prefix //= 10
    return best
