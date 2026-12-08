def count_days(days: int, meetings: list[list[int]]) -> int:
    covered = 0
    block_start, block_end = None, None
    for start, end in sorted(meetings):
        if block_end is None or start > block_end:
            if block_end is not None:
                covered += block_end - block_start + 1
            block_start, block_end = start, end
        else:
            block_end = max(block_end, end)
    if block_end is not None:
        covered += block_end - block_start + 1
    return days - covered
