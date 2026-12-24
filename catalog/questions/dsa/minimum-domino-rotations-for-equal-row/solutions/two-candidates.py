def min_domino_rotations(tops: list[int], bottoms: list[int]) -> int:
    best = -1
    # The shared number must show on the first domino, so only its two halves can be it.
    for x in [tops[0], bottoms[0]]:
        feasible = True
        top_turns = 0  # turns that make every top half x
        bottom_turns = 0  # turns that make every bottom half x
        for i in range(len(tops)):
            if tops[i] != x and bottoms[i] != x:
                feasible = False
                break
            if tops[i] != x:
                top_turns += 1
            if bottoms[i] != x:
                bottom_turns += 1
        if feasible:
            cost = min(top_turns, bottom_turns)
            if best == -1 or cost < best:
                best = cost
    return best
