from collections import Counter


def is_n_straight_hand(hand: list[int], group_size: int) -> bool:
    if len(hand) % group_size != 0:
        return False
    counts = Counter(hand)
    for start in sorted(counts):
        groups_here = counts[start]
        if groups_here == 0:
            continue
        for value in range(start, start + group_size):
            left = counts[value]
            if left < groups_here:
                return False
            counts[value] = left - groups_here
    return True
