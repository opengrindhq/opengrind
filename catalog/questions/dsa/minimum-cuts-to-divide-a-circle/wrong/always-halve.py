def number_of_cuts(n):
    # Wrong on purpose: halves the count every time, forgetting that an odd count needs one cut per slice.
    return n // 2
