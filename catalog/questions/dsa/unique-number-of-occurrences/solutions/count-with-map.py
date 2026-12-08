def unique_occurrences(arr: list[int]) -> bool:
    counts = {}
    for value in arr:
        counts[value] = counts.get(value, 0) + 1
    tallies = list(counts.values())
    return len(tallies) == len(set(tallies))
