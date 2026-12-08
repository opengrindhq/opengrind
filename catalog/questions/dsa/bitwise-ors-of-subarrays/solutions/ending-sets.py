def subarray_bitwise_ors(arr):
    everything = set()
    # The distinct ORs of the runs that end at the current position.
    ending_here = set()
    for x in arr:
        ending_here = {y | x for y in ending_here}
        ending_here.add(x)
        everything |= ending_here
    return len(everything)
