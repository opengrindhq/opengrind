def unique_occurrences(arr: list[int]) -> bool:
    counts = {}
    for value in arr:
        count = counts.get(value, 0) + 1
        counts[value] = count
    distinct = set()
    for tally in counts.values():
        distinct.add(tally)  # a set keeps one copy, so an equal count adds nothing
    return len(distinct) == len(counts)
