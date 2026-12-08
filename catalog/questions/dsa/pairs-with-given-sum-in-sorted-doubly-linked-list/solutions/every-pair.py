def pairs_with_sum(values: list[int], k: int) -> list[list[int]]:
    result = []
    for i in range(len(values)):
        for j in range(i + 1, len(values)):
            if values[i] + values[j] == k:
                result.append([values[i], values[j]])
    return result
