def is_n_straight_hand(hand: list[int], group_size: int) -> bool:
    # Wrong on purpose: after sorting, checks only the first and last number of each run.
    if len(hand) % group_size != 0:
        return False
    ordered = sorted(hand)
    for i in range(0, len(ordered), group_size):
        run = ordered[i:i + group_size]
        if run[-1] - run[0] != group_size - 1:
            return False
    return True
