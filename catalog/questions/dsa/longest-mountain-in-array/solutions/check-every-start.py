def longest_mountain(arr):
    n = len(arr)
    best = 0
    for start in range(n):
        top = start
        while top + 1 < n and arr[top + 1] > arr[top]:
            top += 1
        end = top
        while end + 1 < n and arr[end + 1] < arr[end]:
            end += 1
        if top > start and end > top:
            length = end - start + 1
            best = max(best, length)
    return best
