def count_complete_day_pairs(hours: list[int]) -> int:
    # Wrong on purpose: a task that is whole days looks for a leftover of 24, which no task has.
    counts = [0] * 25
    pairs = 0
    for length in hours:
        leftover = length % 24
        pairs += counts[24 - leftover]
        counts[leftover] += 1
    return pairs
