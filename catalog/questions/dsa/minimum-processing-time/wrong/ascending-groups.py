def min_processing_time(processor_time: list[int], tasks: list[int]) -> int:
    # Wrong on purpose: hands out the shortest tasks first, so the longest one lands on a late processor.
    starts = sorted(processor_time)
    shortest_first = sorted(tasks)
    latest = 0
    for i, free_at in enumerate(starts):
        last = 4 * i + 3
        longest = shortest_first[last]
        finish = free_at + longest
        latest = max(latest, finish)
    return latest
