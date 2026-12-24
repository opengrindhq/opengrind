def free_time(schedule: list[list[int]]) -> list[list[int]]:
    blocks = sorted((start, end) for flat in schedule for start, end in zip(flat[0::2], flat[1::2]))
    merged = []
    for start, end in blocks:
        if merged and start <= merged[-1][1]:
            # Overlapping or touching: the kept block ends at the later of the two ends.
            merged[-1][1] = max(merged[-1][1], end)
        else:
            merged.append([start, end])
    # Each gap runs from the end of one kept block to the start of the next.
    return [[merged[i][1], merged[i + 1][0]] for i in range(len(merged) - 1)]
