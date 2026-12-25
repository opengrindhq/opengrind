def count_days(days: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: an overlapping meeting moves the block's end to its own end, even when that is earlier.
    ordered = sorted(meetings)
    covered = 0
    block_start, block_end = None, None
    for start, end in ordered:
        if block_end is None or start > block_end:
            if block_end is not None:
                covered += block_end - block_start + 1
            block_start, block_end = start, end
        else:
            block_end = end
    if block_end is not None:
        covered += block_end - block_start + 1
    return days - covered
