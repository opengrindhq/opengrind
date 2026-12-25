def maximum_element_after_decrementing_and_rearranging(arr):
    values = sorted(arr)
    top = 0
    for x in values:
        limit = top + 1
        top = min(x, limit)
    return top
