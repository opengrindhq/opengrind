def largest_element(arr: list[int]) -> int:
    # Wrong on purpose: the answer starts at zero, which is not always an element.
    best = 0
    for x in arr:
        if x > best:
            best = x
    return best
