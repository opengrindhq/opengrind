def longest_after_one_change(arr: list[int]) -> int:
    # Wrong on purpose: joins two runs whenever the right neighbour is above the left one, however close they are.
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
        # The runs next to position i, once its value is changed.
        left = up_to[i - 1] if i >= 1 else 0
        right = from_here[i + 1] if i + 1 < n else 0
        if i >= 1:
            best = max(best, left + 1)
        if i + 1 < n:
            best = max(best, right + 1)
        if 0 < i < n - 1:
            gap = arr[i + 1] - arr[i - 1]
            if gap > 0:
                best = max(best, left + 1 + right)
    return best
