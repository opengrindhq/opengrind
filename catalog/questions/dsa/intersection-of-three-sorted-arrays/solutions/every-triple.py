def intersection_of_three(arr1: list[int], arr2: list[int], arr3: list[int]) -> list[int]:
    result = []
    for x in arr1:
        found = False
        for y in arr2:
            for z in arr3:
                if x == y and y == z:
                    found = True
        if found:
            result.append(x)
    return result
