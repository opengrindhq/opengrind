def max_sum(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: at each index keep the orientation that links better to the previous bottom, ignoring the next link.
    bottom = arr2[0]
    total = abs(arr1[0] - arr2[0])
    for i in range(1, len(arr1)):
        x, y = arr1[i], arr2[i]
        if abs(y - bottom) > abs(x - bottom):
            x, y = y, x
        total += abs(x - bottom) + abs(x - y)
        bottom = y
    return total
