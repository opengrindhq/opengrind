def tallest_billboard(rods: list[int]) -> int:
    # Wrong on purpose: one table read and written at the same time, so a rod can be read back and used again.
    total = sum(rods)
    best = [-1] * (total + 1)  # gap between the posts -> the tallest the shorter post can be
    best[0] = 0
    for rod in rods:
        for gap in range(total + 1):
            shorter = best[gap]
            if shorter < 0:
                continue
            if gap + rod <= total:
                best[gap + rod] = max(best[gap + rod], shorter)
            new_gap = abs(gap - rod)
            best[new_gap] = max(best[new_gap], shorter + min(gap, rod))
    return best[0]
