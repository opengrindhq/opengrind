def maximum_element_after_decrementing_and_rearranging(arr):
    # Wrong on purpose: each value is capped against the previous value as it was before lowering.
    value = 0
    previous = 0
    for x in sorted(arr):
        value = min(x, previous + 1)
        previous = x
    return value
