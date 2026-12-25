def distinct_counts(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: when a value's last copy leaves, its entry stays at 0 and is still counted.
    counts = {}
    for i in range(k):
        joining = arr[i]
        counts[joining] = counts.get(joining, 0) + 1
    result = [len(counts)]
    for i in range(k, len(arr)):
        leaving = arr[i - k]
        counts[leaving] -= 1
        joining = arr[i]
        counts[joining] = counts.get(joining, 0) + 1
        result.append(len(counts))
    return result
