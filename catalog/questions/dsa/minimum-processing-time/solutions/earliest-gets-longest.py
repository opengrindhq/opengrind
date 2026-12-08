def min_processing_time(processor_time: list[int], tasks: list[int]) -> int:
    starts = sorted(processor_time)
    longest_first = sorted(tasks, reverse=True)
    # Each processor's group is the next four tasks, and its longest task is the first of them.
    return max(start + longest_first[4 * i] for i, start in enumerate(starts))
