def is_rectangle_overlap(rec1: list[int], rec2: list[int]) -> bool:
    # Wrong on purpose: rectangles that only share an edge or a corner count as overlapping.
    return rec1[0] <= rec2[2] and rec2[0] <= rec1[2] and rec1[1] <= rec2[3] and rec2[1] <= rec1[3]
