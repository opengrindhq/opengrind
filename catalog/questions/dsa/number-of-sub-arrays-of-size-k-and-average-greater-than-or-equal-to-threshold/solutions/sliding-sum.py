def num_of_subarrays(arr: list[int], k: int, threshold: int) -> int:
    # A run's average is at least threshold exactly when its sum is at least k * threshold.
    target = k * threshold
    first = sum(arr[j] for j in range(k))  # the first run, added up once
    window = first
    count = 1 if window >= target else 0
    for i in range(k, len(arr)):
        entering = arr[i]
        leaving = arr[i - k]
        window += entering - leaving
        if window >= target:
            count += 1
    return count
