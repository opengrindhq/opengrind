def distinct_counts(arr: list[int], k: int) -> list[int]:
    counts = {}  # each value in the window -> how many copies are inside
    for i in range(k):
        joining = arr[i]
        counts[joining] = counts.get(joining, 0) + 1
    result = [len(counts)]
    for i in range(k, len(arr)):
        leaving = arr[i - k]
        counts[leaving] -= 1
        if counts[leaving] == 0:
            del counts[leaving]  # the last copy left
        joining = arr[i]
        counts[joining] = counts.get(joining, 0) + 1
        result.append(len(counts))
    return result
