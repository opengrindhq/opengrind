def distinct_counts(arr: list[int], k: int) -> list[int]:
    # Wrong on purpose: the total drops whenever a value leaves, even when another copy is still inside.
    counts = {}
    total = 0
    for i in range(k):
        joining = arr[i]
        if counts.get(joining, 0) == 0:
            total += 1
        counts[joining] = counts.get(joining, 0) + 1
    result = [total]
    for i in range(k, len(arr)):
        leaving = arr[i - k]
        counts[leaving] -= 1
        total -= 1
        joining = arr[i]
        if counts.get(joining, 0) == 0:
            total += 1
        counts[joining] = counts.get(joining, 0) + 1
        result.append(total)
    return result
