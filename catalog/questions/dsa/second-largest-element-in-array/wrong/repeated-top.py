def second_largest(arr: list[int]) -> int:
    # Wrong on purpose: a copy of the largest value is taken as the second largest.
    top = None
    second = None
    for x in arr:
        if top is None or x >= top:
            second = top
            top = x
        elif second is None or x > second:
            second = x
    return -1 if second is None else second
