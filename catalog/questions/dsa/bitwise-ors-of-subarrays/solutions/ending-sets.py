def subarray_bitwise_ors(arr):
    everything = set()
    # The distinct ORs of the runs that end at the current position.
    ending_here = set()
    for x in arr:
        candidates = [y | x for y in ending_here]  # every earlier run, longer by x
        candidates.append(x)                       # and x as a run of its own
        ending_here = set(candidates)
        everything |= ending_here
    return len(everything)
