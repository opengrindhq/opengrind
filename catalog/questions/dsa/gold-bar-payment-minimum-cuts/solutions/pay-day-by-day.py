def hand_over(pieces: list[int], day: int) -> list[int]:
    """The pieces that add up to `day` shares, or an empty list when they can't."""
    chosen = []
    left = day
    for piece in reversed(pieces):
        if piece <= left:
            chosen.append(piece)
            left -= piece
    return chosen if left == 0 else []


def min_cuts(days: int) -> int:
    pieces = []
    used = 0  # shares of the bar already made into pieces
    day = 1
    while day <= days:
        held = hand_over(pieces, day)
        if held:
            day += 1
        else:
            size = min(day, days - used)
            pieces.append(size)
            used += size
    return len(pieces) - 1
