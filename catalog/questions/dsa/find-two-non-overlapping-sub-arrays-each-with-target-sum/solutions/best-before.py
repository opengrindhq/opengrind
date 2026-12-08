def min_sum_of_lengths(arr, target):
    n = len(arr)
    INF = float("inf")

    # shortest_ending_by[i]: the shortest target-sum subarray that ends at or before index i
    shortest_ending_by = [INF] * n
    shortest = INF
    left = 0
    window = 0
    for right in range(n):
        window += arr[right]
        while window > target:
            window -= arr[left]
            left += 1
        if window == target:
            shortest = min(shortest, right - left + 1)
        shortest_ending_by[right] = shortest

    answer = INF
    left = 0
    window = 0
    for right in range(n):
        window += arr[right]
        while window > target:
            window -= arr[left]
            left += 1
        if window == target and left > 0 and shortest_ending_by[left - 1] < INF:
            answer = min(answer, (right - left + 1) + shortest_ending_by[left - 1])
    return -1 if answer == INF else answer
