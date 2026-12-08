def min_processing_time(processor_time: list[int], tasks: list[int]) -> int:
    # Wrong on purpose: hands out the shortest tasks first, so the longest one lands on a late processor.
    starts = sorted(processor_time)
    shortest_first = sorted(tasks)
    return max(start + shortest_first[4 * i + 3] for i, start in enumerate(starts))
