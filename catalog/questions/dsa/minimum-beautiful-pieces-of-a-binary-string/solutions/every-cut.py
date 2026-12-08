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

    def fewest_from(start: int) -> int:
        if start == n:
            return 0
        best = unreachable
        for end in range(start + 1, n + 1):
            if is_beautiful(s[start:end]):
                best = min(best, 1 + fewest_from(end))
        return best

    answer = fewest_from(0)
    return answer if answer < unreachable else -1
