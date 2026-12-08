def max_or_sum(arr1: list[int], arr2: list[int]) -> int:
    a = 0
    for x in arr1:
        a |= x
    b = 0
    for x in arr2:
        b |= x
    return a + b
