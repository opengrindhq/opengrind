def min_sum_of_lengths(arr, target):
    windows = []
    n = len(arr)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += arr[end]
            if total == target:
                windows.append((start, end))
            if total >= target:
                break
    best = -1
    for i in range(len(windows)):
        for j in range(i + 1, len(windows)):
            first, second = windows[i], windows[j]
            if first[1] < second[0] or second[1] < first[0]:
                length = (first[1] - first[0] + 1) + (second[1] - second[0] + 1)
                if best == -1 or length < best:
                    best = length
    return best
