def largest_sum_after_k_negations(nums, k):
    arr = sorted(nums)
    for i in range(len(arr)):
        if arr[i] < 0 and k > 0:
            arr[i] = -arr[i]
            k -= 1
    if k % 2 == 1:
        arr[0] = -arr[0]
    return sum(arr)
