def largest_sum_after_k_negations(nums, k):
    arr = list(nums)
    total = sum(arr)
    for flip in range(1, k + 1):
        min_idx = 0
        for i in range(1, len(arr)):
            if arr[i] < arr[min_idx]:
                min_idx = i
        min_val = arr[min_idx]
        arr[min_idx] = -min_val
        total -= 2 * min_val  # a negative min_val raises the total
    return total
