def distinct_counts(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: a value whose count reaches zero keeps its key, so it still counts.
    counts = {}
    for x in arr[:k]:
        counts[x] = counts.get(x, 0) + 1
    result = [len(counts)]
    for i in range(k, len(arr)):
        counts[arr[i - k]] -= 1
        x = arr[i]
        counts[x] = counts.get(x, 0) + 1
        result.append(len(counts))
    return result
