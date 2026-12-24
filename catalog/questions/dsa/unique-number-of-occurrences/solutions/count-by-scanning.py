def unique_occurrences(arr: list[int]) -> bool:
    distinct = list(set(arr))
    counts = []
    for value in distinct:
        count = arr.count(value)  # reads the whole list
        counts.append(count)
    return len(set(counts)) == len(counts)
