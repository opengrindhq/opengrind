def largest_sum_after_k_negations(nums, k):
    arr = list(nums)
    for _ in range(k):
        min_idx = 0
        min_val = arr[0]
        for i in range(1, len(arr)):
            if arr[i] < min_val:
                min_val = arr[i]
                min_idx = i
        arr[min_idx] = -arr[min_idx]
    return sum(arr)
