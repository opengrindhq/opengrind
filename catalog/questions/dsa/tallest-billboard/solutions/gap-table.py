def tallest_billboard(rods: list[int]) -> int:
    # gap between the posts -> the tallest the shorter post can be at that gap
    best = {0: 0}
    for rod in rods:
        nxt = dict(best)  # leaving this rod out keeps every entry
        for gap, shorter in best.items():
            # the rod joins the taller post: the gap grows, the shorter post stays
            wider = gap + rod
            nxt[wider] = max(nxt.get(wider, -1), shorter)
            # the rod joins the shorter post; if that passes the taller one, the posts swap roles
            if rod <= gap:
                new_gap, new_shorter = gap - rod, shorter + rod
            else:
                new_gap, new_shorter = rod - gap, shorter + gap
            nxt[new_gap] = max(nxt.get(new_gap, -1), new_shorter)
        best = nxt
    return best[0]
