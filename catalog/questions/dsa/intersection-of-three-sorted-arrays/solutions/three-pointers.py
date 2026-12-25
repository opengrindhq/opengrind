def intersection_of_three(arr1: list[int], arr2: list[int], arr3: list[int]) -> list[int]:
    i = j = k = 0
    result = []
    while i < len(arr1) and j < len(arr2) and k < len(arr3):
        a, b, c = arr1[i], arr2[j], arr3[k]
        if a == b == c:
            result.append(a)
            i += 1
            j += 1
            k += 1
        else:
            # A list with a larger front has no copy of the smallest left, so drop the smallest wherever it leads.
            smallest = min(a, b, c)
            if a == smallest:
                i += 1
            if b == smallest:
                j += 1
            if c == smallest:
                k += 1
    return result
