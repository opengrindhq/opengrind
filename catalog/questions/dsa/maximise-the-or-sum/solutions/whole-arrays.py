def max_or_sum(arr1: list[int], arr2: list[int]) -> int:
    a = 0  # the OR of arr1 so far
    b = 0  # the OR of arr2 so far
    for i in range(len(arr1)):
        a |= arr1[i]
        b |= arr2[i]
    return a + b
