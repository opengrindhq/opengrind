def num_of_subarrays(arr: list[int], k: int, threshold: int) -> int:
    # A run's average is at least threshold exactly when its sum is at least k * threshold.
    target = k * threshold
    count = 0
    for start in range(len(arr) - k + 1):
        total = sum(arr[j] for j in range(start, start + k))  # every number of this run, from scratch
        if total >= target:
            count += 1
    return count
