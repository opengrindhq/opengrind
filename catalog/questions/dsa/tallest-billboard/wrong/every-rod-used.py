def tallest_billboard(rods: list[int]) -> int:
    # Wrong on purpose: every rod must go on one of the two posts, so no rod can be left out.
    gap = {0: 0}  # gap between the posts -> the tallest the shorter post can be
    for rod in rods:
        nxt = {}
        for g, short in gap.items():
            for new_gap, new_short in ((g + rod, short), (abs(g - rod), short + min(rod, g))):
                if nxt.get(new_gap, -1) < new_short:
                    nxt[new_gap] = new_short
        gap = nxt
    return gap.get(0, 0)
