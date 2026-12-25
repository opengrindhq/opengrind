def subarray_bitwise_ors(arr):
    everything = set()
    for start in range(len(arr)):
        acc = 0
        for end in range(start, len(arr)):
            acc |= arr[end]  # the OR of the run from start to end
            everything.add(acc)
    return len(everything)
