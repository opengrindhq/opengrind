def distinct_counts(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: the distinct total drops on every removal, even when copies of the value remain.
    counts = {}
    distinct = 0
    for x in arr[:k]:
        if counts.get(x, 0) == 0:
            distinct += 1
        counts[x] = counts.get(x, 0) + 1
    result = [distinct]
    for i in range(k, len(arr)):
        counts[arr[i - k]] -= 1
        distinct -= 1
        x = arr[i]
        if counts.get(x, 0) == 0:
            distinct += 1
        counts[x] = counts.get(x, 0) + 1
        result.append(distinct)
    return result
