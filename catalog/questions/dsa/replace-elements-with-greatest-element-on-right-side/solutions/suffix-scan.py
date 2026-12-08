def replace_elements(arr: list[int]) -> list[int]:
    n = len(arr)
    result = []
    for i in range(n):
        best = -1
        for j in range(i + 1, n):
            if arr[j] > best:
                best = arr[j]
        result.append(best)
    return result
