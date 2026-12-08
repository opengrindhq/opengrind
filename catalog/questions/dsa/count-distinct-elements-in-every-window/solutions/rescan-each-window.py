def distinct_counts(arr: list[int], k: int) -> list[int]:
    result = []
    for start in range(len(arr) - k + 1):
        seen = []
        for x in arr[start:start + k]:
            if x not in seen:
                seen.append(x)
        result.append(len(seen))
    return result
