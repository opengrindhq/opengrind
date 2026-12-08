def subarray_bitwise_ors(arr):
    seen = set()
    for i in range(len(arr)):
        acc = 0
        for j in range(i, len(arr)):
            acc |= arr[j]
            seen.add(acc)
    return len(seen)
