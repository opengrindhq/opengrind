def maximum_element_after_decrementing_and_rearranging(arr):
    # Wrong on purpose: each limit comes from the value before as given, not from what it was lowered to.
    values = sorted(arr)
    top = 0
    previous = 0
    for x in values:
        limit = previous + 1
        top = min(x, limit)
        previous = x
    return top
