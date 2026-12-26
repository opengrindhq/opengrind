def can_be_equal(target, arr):
    items = list(arr)
    n = len(items)
    for start in range(n):
        wanted = target[start]
        found = start
        while found < n - 1 and items[found] != wanted:
            found += 1
        if items[found] != wanted:
            return False  # a reversal never makes a value that isn't there
        # The run from start to found ends with the wanted value, so reversing it puts that value first.
        items[start:found + 1] = items[start:found + 1][::-1]
    return True
