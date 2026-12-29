def min_processing_time(processor_time: list[int], tasks: list[int]) -> int:
    starts = sorted(processor_time)
    longest_first = sorted(tasks, reverse=True)
    latest = 0
    for i, free_at in enumerate(starts):
        # Each processor's group is the next four tasks, and the first of them is its longest.
        first = 4 * i
        longest = longest_first[first]
        finish = free_at + longest
        latest = max(latest, finish)
    return latest
