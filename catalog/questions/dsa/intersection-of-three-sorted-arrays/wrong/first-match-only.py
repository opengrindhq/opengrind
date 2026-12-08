def intersection_of_three(arr1: list[int], arr2: list[int], arr3: list[int]) -> list[int]:
    i = j = k = 0
    while i < len(arr1) and j < len(arr2) and k < len(arr3):
        a, b, c = arr1[i], arr2[j], arr3[k]
        if a == b == c:
            return [a]
        smallest = min(a, b, c)
        if a == smallest:
            i += 1
        if b == smallest:
            j += 1
        if c == smallest:
            k += 1
    return []
