def distinct_counts(arr: list[int], k: int) -> list[int]:
    counts = {}
    for x in arr[:k]:
        counts[x] = counts.get(x, 0) + 1
    result = [len(counts)]
    for i in range(k, len(arr)):
        out = arr[i - k]
        counts[out] -= 1
        if counts[out] == 0:
            del counts[out]
        x = arr[i]
        counts[x] = counts.get(x, 0) + 1
        result.append(len(counts))
    return result
