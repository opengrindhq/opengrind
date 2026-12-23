def pairs_with_sum(values: list[int], k: int) -> list[list[int]]:
    n = len(values)
    result = []
    for i in range(n - 1):
        for j in range(i + 1, n):
            total = values[i] + values[j]
            if total == k:
                result.append([values[i], values[j]])
    return result
