def subarray_bitwise_ors(arr):
    # Wrong on purpose: only the runs that end at the last element are counted.
    ending_here = set()
    for x in arr:
        ending_here = {y | x for y in ending_here}
        ending_here.add(x)
    return len(ending_here)
