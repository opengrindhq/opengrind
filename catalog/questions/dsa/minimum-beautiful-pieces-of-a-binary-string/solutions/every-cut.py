def is_beautiful(piece: str) -> bool:
    if piece[0] != "1":
        return False
    value = int(piece, 2)
    while value % 5 == 0:
        value //= 5
    return value == 1


def minimum_beautiful_substrings(s: str) -> int:
    n = len(s)
    unreachable = float("inf")  # more pieces than any cut can have

    def fewest_from(start: int) -> int:
        # Fewest beautiful pieces for s[start:], trying every one that could come first.
        if start == n:
            return 0
        best = unreachable
        for end in range(start + 1, n + 1):
            piece = s[start:end]
            if is_beautiful(piece):
                rest = fewest_from(end)
                count = rest + 1
                best = min(best, count)
        return best

    answer = fewest_from(0)
    return answer if answer < unreachable else -1
