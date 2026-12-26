def distinct_counts(arr: list[int], k: int) -> list[int]:
    result = []
    for start in range(len(arr) - k + 1):
        seen = []  # one copy of each value in this window
        for value in arr[start:start + k]:
            if value not in seen:
                seen.append(value)
        result.append(len(seen))
    return result
