def is_beautiful(piece: str) -> bool:
    if piece[0] != "1":
        return False
    value = int(piece, 2)
    while value % 5 == 0:
        value //= 5
    return value == 1


def minimum_beautiful_substrings(s: str) -> int:
    n = len(s)
    unreachable = n + 1
    best = [0] + [unreachable] * n
    for end in range(1, n + 1):
        for start in range(end):
            if best[start] < unreachable and is_beautiful(s[start:end]):
                best[end] = min(best[end], best[start] + 1)
    return best[n] if best[n] < unreachable else -1
