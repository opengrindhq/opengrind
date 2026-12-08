def sort_two_runs(arr):
    # Wrong on purpose: assume both runs are the same size and split at the middle.
    mid = len(arr) // 2
    first, second = arr[:mid], arr[mid:]
    merged = []
    i = j = 0
    while i < len(first) and j < len(second):
        if first[i] <= second[j]:
            merged.append(first[i])
            i += 1
        else:
            merged.append(second[j])
            j += 1
    merged += first[i:]
    merged += second[j:]
    arr[:] = merged
