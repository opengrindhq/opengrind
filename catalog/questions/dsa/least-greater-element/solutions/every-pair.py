def least_greater_element(arr: list[int]) -> list[int]:
    result = []
    for i, x in enumerate(arr):
        best = -1
        for v in arr[i + 1:]:
            if v > x and (best == -1 or v < best):
                best = v
        result.append(best)
    return result
