def max_delete_operations(s):
    n = len(s)
    start = 0
    count = 0
    while start < n:
        end = n  # no block works: delete everything that is left
        for size in range(1, (n - start) // 2 + 1):
            middle = start + size
            if s[start:middle] == s[middle:middle + size]:
                end = middle
                break
        count += 1
        start = end
    return count
