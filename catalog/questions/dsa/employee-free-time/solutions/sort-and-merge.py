def free_time(schedule: list[list[int]]) -> list[list[int]]:
    blocks = sorted((s, e) for flat in schedule for s, e in zip(flat[0::2], flat[1::2]))
    merged = []
    for s, e in blocks:
        if merged and s <= merged[-1][1]:
            # Overlapping or touching: the kept block ends at the later of the two ends.
            merged[-1][1] = max(merged[-1][1], e)
        else:
            merged.append([s, e])
    # Each gap runs from the end of one kept block to the start of the next.
    return [[merged[i][1], merged[i + 1][0]] for i in range(len(merged) - 1)]
