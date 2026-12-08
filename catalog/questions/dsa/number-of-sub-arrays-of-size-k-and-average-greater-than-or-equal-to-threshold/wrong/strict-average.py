def num_of_subarrays(arr: list[int], k: int, threshold: int) -> int:
    # Wrong on purpose: counts only runs whose average is strictly above the threshold.
    count = 0
    for start in range(len(arr) - k + 1):
        if sum(arr[start:start + k]) > k * threshold:
            count += 1
    return count
