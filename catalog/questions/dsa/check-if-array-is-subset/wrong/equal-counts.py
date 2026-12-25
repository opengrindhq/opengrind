def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    # Wrong on purpose: demands equal counts in both lists.
    counts = {}
    for value in arr1:
        counts[value] = counts.get(value, 0) + 1
    for value in arr2:
        counts[value] = counts.get(value, 0) - 1
    return all(count == 0 for count in counts.values())
