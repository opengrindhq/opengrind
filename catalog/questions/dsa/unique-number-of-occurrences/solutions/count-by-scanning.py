def unique_occurrences(arr: list[int]) -> bool:
    counts = [arr.count(value) for value in set(arr)]
    return len(counts) == len(set(counts))
