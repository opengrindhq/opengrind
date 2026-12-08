def second_largest_and_smallest(a: list[int]) -> list[int]:
    # Wrong on purpose: both smallest slots start at the first value, so a first value that is the minimum never leaves the second slot.
    low1 = low2 = a[0]
    high1 = high2 = -1
    for x in a:
        if x < low1:
            low1, low2 = x, low1
        elif x < low2:
            low2 = x
        if x > high1:
            high1, high2 = x, high1
        elif x > high2:
            high2 = x
    return [high2, low2]
