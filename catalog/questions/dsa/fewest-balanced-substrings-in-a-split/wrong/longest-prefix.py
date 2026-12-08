from collections import Counter


def fewest_balanced_pieces(s: str) -> int:
    # Wrong on purpose: always cut off the longest balanced piece at the front.
    pieces = 0
    start = 0
    while start < len(s):
        end = start + 1
        for stop in range(start + 1, len(s) + 1):
            if len(set(Counter(s[start:stop]).values())) == 1:
                end = stop
        start = end
        pieces += 1
    return pieces
