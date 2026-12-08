def unique_occurrences(arr: list[int]) -> bool:
    # Wrong on purpose: the value is used as the index, so a negative value wraps onto a large positive slot.
    tally = [0] * 1001
    for value in arr:
        tally[value] += 1
    occurrences = [count for count in tally if count > 0]
    return len(occurrences) == len(set(occurrences))
