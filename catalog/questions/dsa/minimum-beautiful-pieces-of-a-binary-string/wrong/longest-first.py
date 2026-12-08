def is_beautiful(piece: str) -> bool:
    if piece[0] != "1":
        return False
    value = int(piece, 2)
    while value % 5 == 0:
        value //= 5
    return value == 1


def minimum_beautiful_substrings(s: str) -> int:
    # Wrong on purpose: always take the longest beautiful piece that starts here.
    n = len(s)
    pos = 0
    count = 0
    while pos < n:
        longest = 0
        for end in range(pos + 1, n + 1):
            if is_beautiful(s[pos:end]):
                longest = end - pos
        if longest == 0:
            return -1
        pos += longest
        count += 1
    return count
