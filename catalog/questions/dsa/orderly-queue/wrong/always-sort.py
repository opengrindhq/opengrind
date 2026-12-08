def orderly_queue(s, k):
    # Wrong on purpose: sorts the letters whatever k is, which misses the single-rotation case.
    return "".join(sorted(s))
