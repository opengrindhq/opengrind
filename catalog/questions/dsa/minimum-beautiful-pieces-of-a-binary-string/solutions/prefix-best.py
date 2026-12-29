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
    # best[i] is the fewest beautiful pieces that cover the first i digits.
    best = [0] + [unreachable] * n
    for end in range(1, n + 1):
        for start in range(end):
            if best[start] < unreachable and is_beautiful(s[start:end]):
                count = best[start] + 1
                best[end] = min(best[end], count)
    return best[n] if best[n] < unreachable else -1
