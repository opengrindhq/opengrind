def num_of_subarrays(arr: list[int], k: int, threshold: int) -> int:
    # A run's average is at least threshold exactly when its sum is at least k * threshold.
    target = k * threshold
    window = sum(arr[:k])
    count = 1 if window >= target else 0
    for i in range(k, len(arr)):
        # The run moves one place right: arr[i - k] leaves on the left, arr[i] arrives on the right.
        window += arr[i] - arr[i - k]
        if window >= target:
            count += 1
    return count
