def num_of_subarrays(arr: list[int], k: int, threshold: int) -> int:
    # Wrong on purpose: compares each run's sum with the threshold, not with k times the threshold.
    count = 0
    for start in range(len(arr) - k + 1):
        if sum(arr[start:start + k]) >= threshold:
            count += 1
    return count
