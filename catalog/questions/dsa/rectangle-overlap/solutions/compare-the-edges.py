def share_stretch(start1: int, end1: int, start2: int, end2: int) -> bool:
    # The second span may lie wholly before the first, or wholly after it. Meeting at one point counts as apart.
    not_before = start1 < end2
    not_after = start2 < end1
    return not_before and not_after


def is_rectangle_overlap(rec1: list[int], rec2: list[int]) -> bool:
    left1, bottom1, right1, top1 = rec1
    left2, bottom2, right2, top2 = rec2
    across = share_stretch(left1, right1, left2, right2)
    up = share_stretch(bottom1, top1, bottom2, top2)
    return across and up
