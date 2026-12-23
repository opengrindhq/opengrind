from collections import Counter


def is_n_straight_hand(hand: list[int], group_size: int) -> bool:
    # Wrong on purpose: checks that a needed number is there, not that enough cards of it are.
    if len(hand) % group_size != 0:
        return False
    counts = Counter(hand)
    for start in sorted(counts):
        groups_here = counts[start]
        if groups_here == 0:
            continue
        for value in range(start, start + group_size):
            if counts[value] == 0:
                return False
            counts[value] = max(0, counts[value] - groups_here)
    return True
