def min_sum_of_lengths(arr, target):
    n = len(arr)
    INF = float("inf")

    # shortest_by[i]: the length of the shortest target-sum run that ends at or before index i
    shortest_by = [INF] * n
    best = INF
    left = 0
    window = 0
    for right in range(n):
        window += arr[right]
        while window > target:
            window -= arr[left]
            left += 1
        if window == target:
            length = right - left + 1
            best = min(best, length)
        shortest_by[right] = best

    answer = INF
    left = 0
    window = 0
    for right in range(n):
        window += arr[right]
        while window > target:
            window -= arr[left]
            left += 1
        if window == target:
            length = right - left + 1
            # The partner must finish before this run starts.
            if left > 0 and shortest_by[left - 1] < INF:
                total = length + shortest_by[left - 1]
                answer = min(answer, total)
    return -1 if answer == INF else answer
