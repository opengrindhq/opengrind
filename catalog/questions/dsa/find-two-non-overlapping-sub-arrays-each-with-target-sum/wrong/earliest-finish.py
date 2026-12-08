def min_sum_of_lengths(arr, target):
    n = len(arr)

    # Take the first run that reaches the target, then the shortest run after it.
    first_len = None
    first_end = None
    total = 0
    left = 0
    for right in range(n):
        total += arr[right]
        while total > target:
            total -= arr[left]
            left += 1
        if total == target:
            first_len = right - left + 1
            first_end = right
            break
    if first_len is None:
        return -1

    best = None
    for start in range(first_end + 1, n):
        total = 0
        for end in range(start, n):
            total += arr[end]
            if total == target:
                length = end - start + 1
                if best is None or length < best:
                    best = length
                break
            if total > target:
                break
    if best is None:
        return -1
    return first_len + best
