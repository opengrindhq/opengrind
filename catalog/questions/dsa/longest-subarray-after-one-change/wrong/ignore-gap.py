def longest_after_one_change(arr: list[int]) -> int:
    # Wrong on purpose: joins two runs whenever the neighbours go up, ignoring how far apart they are.
    n = len(arr)
    up_to = [1] * n
    for i in range(1, n):
        if arr[i] > arr[i - 1]:
            up_to[i] = up_to[i - 1] + 1
    from_here = [1] * n
    for i in range(n - 2, -1, -1):
        if arr[i] < arr[i + 1]:
            from_here[i] = from_here[i + 1] + 1
    best = max(up_to)
    for i in range(n):
        if i >= 1:
            best = max(best, up_to[i - 1] + 1)
        if i + 1 < n:
            best = max(best, from_here[i + 1] + 1)
        if 0 < i < n - 1 and arr[i + 1] > arr[i - 1]:
            best = max(best, up_to[i - 1] + 1 + from_here[i + 1])
    return best
