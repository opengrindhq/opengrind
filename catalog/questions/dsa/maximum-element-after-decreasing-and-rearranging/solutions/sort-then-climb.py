def maximum_element_after_decrementing_and_rearranging(arr):
    top = 0
    for x in sorted(arr):
        top = min(x, top + 1)
    return top
