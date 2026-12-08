def free_time(schedule: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: only overlapping blocks merge, so touching blocks leave a zero-length gap.
    blocks = sorted((s, e) for flat in schedule for s, e in zip(flat[0::2], flat[1::2]))
    merged = []
    for s, e in blocks:
        if merged and s < merged[-1][1]:
            merged[-1][1] = max(merged[-1][1], e)
        else:
            merged.append([s, e])
    return [[merged[i][1], merged[i + 1][0]] for i in range(len(merged) - 1)]
