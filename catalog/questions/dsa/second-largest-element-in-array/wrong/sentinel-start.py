def second_largest(arr: list[int]) -> int:
    # Wrong on purpose: -1 starts the second slot, so a negative answer below -1 is lost.
    if len(arr) < 2:
        return -1
    top = arr[0]
    second = -1
    for x in arr[1:]:
        if x > top:
            second = top
            top = x
        elif x < top and x > second:
            second = x
    return second
