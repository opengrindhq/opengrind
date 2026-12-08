def min_sum_of_lengths(arr, target):
    answer = None
    best = None
    left = 0
    window = 0
    for right in range(len(arr)):
        window += arr[right]
        while window > target:
            window -= arr[left]
            left += 1
        if window == target:
            length = right - left + 1
            best = length if best is None else min(best, length)
            candidate = length + best
            answer = candidate if answer is None else min(answer, candidate)
    return -1 if answer is None else answer
