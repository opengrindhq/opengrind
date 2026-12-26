def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    count = 0
    for x in arr1:
        clear = True
        for y in arr2:
            gap = abs(x - y)
            # One entry within d settles this value, so the rest need no measuring.
            if gap <= d:
                clear = False
                break
        if clear:
            count += 1
    return count
