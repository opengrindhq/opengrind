def tallest_billboard(rods: list[int]) -> int:
    # gap between the posts -> the tallest the shorter post can be at that gap
    best = {0: 0}
    for rod in rods:
        nxt = dict(best)  # leaving this rod out keeps every state
        for gap, short in best.items():
            # the rod joins the taller post
            nxt[gap + rod] = max(nxt.get(gap + rod, -1), short)
            # the rod joins the shorter post; if that passes the taller one, the posts swap roles
            if rod <= gap:
                new_gap, new_short = gap - rod, short + rod
            else:
                new_gap, new_short = rod - gap, short + gap
            nxt[new_gap] = max(nxt.get(new_gap, -1), new_short)
        best = nxt
    return best.get(0, 0)
