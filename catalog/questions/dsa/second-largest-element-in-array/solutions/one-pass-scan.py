def second_largest(arr: list[int]) -> int:
    top = None
    second = None
    for x in arr:
        if top is None or x > top:
            if top is not None:
                second = top
            top = x
        elif x < top and (second is None or x > second):
            second = x
    return -1 if second is None else second
