def tallest_billboard(rods: list[int]) -> int:
    # gap between the posts -> the tallest the shorter post can be at that gap
    best = {0: 0}
    for rod in rods:
        before = best
        best = dict(before)  # leaving this rod out keeps every entry
        for gap, shorter in before.items():
            # the rod joins the taller post: the gap grows, the shorter post stays
            wider = gap + rod
            best[wider] = max(best.get(wider, -1), shorter)
            # the rod joins the shorter post; if that passes the taller one, the posts swap roles
            if rod <= gap:
                new_gap, new_shorter = gap - rod, shorter + rod
            else:
                new_gap, new_shorter = rod - gap, shorter + gap
            best[new_gap] = max(best.get(new_gap, -1), new_shorter)
    return best[0]
