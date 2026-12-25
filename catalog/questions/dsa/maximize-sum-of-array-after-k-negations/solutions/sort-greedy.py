def largest_sum_after_k_negations(nums, k):
    arr = sorted(nums)
    total = sum(arr)
    for i in range(len(arr)):
        if arr[i] < 0 and k > 0:
            arr[i] = -arr[i]
            k -= 1
            total += 2 * arr[i]
    # Flips still left mean no negative is left. Two flips of one number cancel.
    odd = k % 2
    smallest = min(arr)
    answer = total - 2 * smallest * odd
    return answer
